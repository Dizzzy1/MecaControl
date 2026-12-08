using System.Net.Http;

namespace MecaControlRD.Android.Services
{
    public class ApiService
    {
        private readonly HttpClient httpClient;

        public ApiService()
        {
            var handler = new SocketsHttpHandler
            {
                UseProxy = false,
                ConnectTimeout = TimeSpan.FromSeconds(30)
            };

            httpClient = new HttpClient(handler)
            {
                BaseAddress = new Uri("http://127.0.0.1:5080/"),
                Timeout = TimeSpan.FromSeconds(60)
            };
        }
        public HttpClient Http => httpClient;
    }
}