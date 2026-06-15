using UnityEngine.Networking;

namespace TestTabs.Core.Networking
{
    /// <summary>
    /// Описывает HTTP-запрос, который может быть выполнен через общую очередь сетевых операций.
    /// </summary>
    public interface IApiRequest<T>
    {
        string Url { get; }
        UnityWebRequest CreateWebRequest();
        T Parse(UnityWebRequest request);
    }
}
