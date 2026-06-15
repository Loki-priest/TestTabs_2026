using System;

namespace TestTabs.Core.Networking
{
    /// <summary>
    /// Хранит ошибку HTTP-запроса вместе с кодом ответа сервера.
    /// </summary>
    public sealed class ApiRequestException : Exception
    {
        public long ResponseCode { get; }

        public ApiRequestException(string message, long responseCode) : base(message)
        {
            ResponseCode = responseCode;
        }
    }
}
