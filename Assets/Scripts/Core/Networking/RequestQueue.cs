using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace TestTabs.Core.Networking
{
    /// <summary>
    /// Реализует FIFO-очередь HTTP-запросов с отменой по владельцу или ключу операции.
    /// </summary>
    public sealed class RequestQueue : IRequestQueue, IDisposable
    {
        private readonly LinkedList<IQueuedRequest> _pending = new LinkedList<IQueuedRequest>();
        private readonly CancellationTokenSource _disposeCts = new CancellationTokenSource();
        private IQueuedRequest _active;
        private bool _isProcessing;

        public UniTask<T> EnqueueAsync<T>(IApiRequest<T> request, object owner, string key, CancellationToken cancellationToken = default)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }

            CancellationTokenSource linkedCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, _disposeCts.Token);
            QueuedRequest<T> queuedRequest = new QueuedRequest<T>(request, owner, key, linkedCts);
            _pending.AddLast(queuedRequest);

            if (linkedCts.IsCancellationRequested)
            {
                queuedRequest.Cancel();
            }

            ProcessQueueAsync().Forget(Debug.LogException);
            return queuedRequest.Task;
        }

        public void CancelActiveAndRemoveQueuedByOwner(object owner)
        {
            RemoveQueuedByOwner(owner);

            if (_active != null && ReferenceEquals(_active.Owner, owner))
            {
                _active.Cancel();
            }
        }

        public void RemoveQueuedByOwner(object owner)
        {
            LinkedListNode<IQueuedRequest> node = _pending.First;

            while (node != null)
            {
                LinkedListNode<IQueuedRequest> next = node.Next;
                IQueuedRequest operation = node.Value;

                if (ReferenceEquals(operation.Owner, owner))
                {
                    operation.Cancel();
                    operation.Dispose();
                    _pending.Remove(node);
                }

                node = next;
            }
        }

        public void CancelActiveAndRemoveQueuedByKey(string key)
        {
            RemoveQueuedByKey(key);

            if (_active != null && _active.Key == key)
            {
                _active.Cancel();
            }
        }

        public void RemoveQueuedByKey(string key)
        {
            LinkedListNode<IQueuedRequest> node = _pending.First;

            while (node != null)
            {
                LinkedListNode<IQueuedRequest> next = node.Next;
                IQueuedRequest operation = node.Value;

                if (operation.Key == key)
                {
                    operation.Cancel();
                    operation.Dispose();
                    _pending.Remove(node);
                }

                node = next;
            }
        }

        public void Dispose()
        {
            if (!_disposeCts.IsCancellationRequested)
            {
                _disposeCts.Cancel();
            }

            foreach (IQueuedRequest operation in _pending)
            {
                operation.Cancel();
                operation.Dispose();
            }

            _pending.Clear();
            _active?.Cancel();
            _active = null;
            _disposeCts.Dispose();
        }

        private async UniTask ProcessQueueAsync()
        {
            if (_isProcessing)
            {
                return;
            }

            _isProcessing = true;

            try
            {
                while (_pending.Count > 0 && !_disposeCts.IsCancellationRequested)
                {
                    IQueuedRequest operation = _pending.First.Value;
                    _pending.RemoveFirst();

                    if (operation.IsCancellationRequested)
                    {
                        operation.Dispose();
                        continue;
                    }

                    _active = operation;
                    await operation.ExecuteAsync();
                    _active = null;
                }
            }
            finally
            {
                _active = null;
                _isProcessing = false;

                if (_pending.Count > 0 && !_disposeCts.IsCancellationRequested)
                {
                    ProcessQueueAsync().Forget(Debug.LogException);
                }
            }
        }

        /// <summary>
        /// Описывает внутренний элемент очереди независимо от типа возвращаемого результата.
        /// </summary>
        private interface IQueuedRequest
        {
            object Owner { get; }
            string Key { get; }
            bool IsCancellationRequested { get; }
            void Cancel();
            void Dispose();
            UniTask ExecuteAsync();
        }

        /// <summary>
        /// Хранит один ожидающий HTTP-запрос и завершает связанный с ним UniTask.
        /// </summary>
        private sealed class QueuedRequest<T> : IQueuedRequest
        {
            private readonly IApiRequest<T> _request;
            private readonly CancellationTokenSource _cts;
            private readonly UniTaskCompletionSource<T> _completionSource = new UniTaskCompletionSource<T>();
            private readonly CancellationTokenRegistration _cancellationRegistration;
            private bool _isCancellationRequested;
            private bool _isDisposed;

            public object Owner { get; }
            public string Key { get; }
            public bool IsCancellationRequested => _isCancellationRequested;
            public UniTask<T> Task => _completionSource.Task;

            public QueuedRequest(IApiRequest<T> request, object owner, string key, CancellationTokenSource cts)
            {
                _request = request;
                _cts = cts;
                Owner = owner;
                Key = key ?? string.Empty;
                _cancellationRegistration = cts.Token.Register(OnCancellationRequested);
            }

            public void Cancel()
            {
                if (_isCancellationRequested)
                {
                    return;
                }

                _isCancellationRequested = true;

                if (!_cts.IsCancellationRequested)
                {
                    _cts.Cancel();
                }

                _completionSource.TrySetCanceled(_cts.Token);
            }

            public void Dispose()
            {
                DisposeCts();
            }

            public async UniTask ExecuteAsync()
            {
                if (_isCancellationRequested || _cts.IsCancellationRequested)
                {
                    _isCancellationRequested = true;
                    _completionSource.TrySetCanceled(_cts.Token);
                    DisposeCts();
                    return;
                }

                CancellationToken token = _cts.Token;
                UnityWebRequest webRequest = null;
                CancellationTokenRegistration abortRegistration = default;

                try
                {
                    webRequest = _request.CreateWebRequest();
                    abortRegistration = token.Register(() => webRequest.Abort());

                    await webRequest.SendWebRequest().ToUniTask(cancellationToken: token);

                    if (token.IsCancellationRequested)
                    {
                        _isCancellationRequested = true;
                        _completionSource.TrySetCanceled(token);
                        return;
                    }

                    if (webRequest.result != UnityWebRequest.Result.Success)
                    {
                        string error = string.IsNullOrWhiteSpace(webRequest.error)
                            ? $"Request failed: {webRequest.url}"
                            : webRequest.error;

                        _completionSource.TrySetException(new ApiRequestException(error, webRequest.responseCode));
                        return;
                    }

                    T value = _request.Parse(webRequest);
                    _completionSource.TrySetResult(value);
                }
                catch (OperationCanceledException)
                {
                    _isCancellationRequested = true;
                    _completionSource.TrySetCanceled(token);
                }
                catch (Exception exception)
                {
                    if (token.IsCancellationRequested)
                    {
                        _isCancellationRequested = true;
                        _completionSource.TrySetCanceled(token);
                    }
                    else
                    {
                        _completionSource.TrySetException(exception);
                    }
                }
                finally
                {
                    abortRegistration.Dispose();
                    webRequest?.Dispose();
                    DisposeCts();
                }
            }

            private void OnCancellationRequested()
            {
                _isCancellationRequested = true;
                _completionSource.TrySetCanceled(_cts.Token);
            }

            private void DisposeCts()
            {
                if (_isDisposed)
                {
                    return;
                }

                _isDisposed = true;
                _cancellationRegistration.Dispose();
                _cts.Dispose();
            }
        }
    }
}
