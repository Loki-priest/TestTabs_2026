using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

namespace TestTabs.Core.Networking
{
    /// <summary>
    /// Создает GET-запрос для загрузки текстуры по URL.
    /// </summary>
    public sealed class TextureGetRequest : IApiRequest<Texture2D>
    {
        private readonly IReadOnlyDictionary<string, string> _headers;
        private readonly int _timeoutSeconds;

        public string Url { get; }

        public TextureGetRequest(string url, IReadOnlyDictionary<string, string> headers = null, int timeoutSeconds = 0)
        {
            Url = url;
            _headers = headers;
            _timeoutSeconds = timeoutSeconds;
        }

        public UnityWebRequest CreateWebRequest()
        {
            UnityWebRequest request = UnityWebRequestTexture.GetTexture(Url);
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

        public Texture2D Parse(UnityWebRequest request)
        {
            return DownloadHandlerTexture.GetContent(request);
        }
    }
}
