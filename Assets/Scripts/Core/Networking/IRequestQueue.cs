using System.Threading;
using Cysharp.Threading.Tasks;

namespace TestTabs.Core.Networking
{
    /// <summary>
    /// Последовательно выполняет сетевые запросы и позволяет отменять активные или ожидающие операции.
    /// </summary>
    public interface IRequestQueue
    {
        UniTask<T> EnqueueAsync<T>(IApiRequest<T> request, object owner, string key, CancellationToken cancellationToken = default);
        void CancelActiveAndRemoveQueuedByOwner(object owner);
        void RemoveQueuedByOwner(object owner);
        void CancelActiveAndRemoveQueuedByKey(string key);
        void RemoveQueuedByKey(string key);
    }
}
