using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

namespace TestTabs.Core.Networking
{
    /// <summary>
    /// Создает GET-запрос за JSON-данными и преобразует DTO в доменную модель.
    /// </summary>
    public sealed class JsonGetRequest<TDto, TResult> : IApiRequest<TResult>
    {
        private readonly Func<TDto, TResult> _mapper;
        private readonly IReadOnlyDictionary<string, string> _headers;
        private readonly int _timeoutSeconds;

        public string Url { get; }

        public JsonGetRequest(string url, Func<TDto, TResult> mapper, IReadOnlyDictionary<string, string> headers = null, int timeoutSeconds = 0)
        {
            Url = url;
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            _headers = headers;
            _timeoutSeconds = timeoutSeconds;
        }

        public UnityWebRequest CreateWebRequest()
        {
            UnityWebRequest request = UnityWebRequest.Get(Url);
            request.timeout = _timeoutSeconds;

            if (_headers != null)
            {
                foreach (KeyValuePair<string, string> header in _headers)
                {
                    request.SetRequestHeader(header.Key, header.Value);
                }
            }

            return request;
        }

        public TResult Parse(UnityWebRequest request)
        {
            string json = request.downloadHandler.text;
            TDto dto = JsonUtility.FromJson<TDto>(json);
            return _mapper(dto);
        }
    }
}
