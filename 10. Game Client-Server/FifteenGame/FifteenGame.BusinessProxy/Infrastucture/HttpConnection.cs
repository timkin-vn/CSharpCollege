using System;
using System.Configuration;
using System.Net.Http;
using System.Net.Http.Headers;

namespace FifteenGame.BusinessProxy.Infrastucture
{
    internal static class HttpConnection
    {
        public static HttpClient HttpClient
        {
            get
            {
                var server = new Uri(ConfigurationManager.AppSettings["ServerConnection"]);
                var client = new HttpClient(new HttpClientHandler { UseProxy = !server.IsLoopback })
                {
                    BaseAddress = server,
                    Timeout = TimeSpan.FromSeconds(30)
                };
                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
                return client;
            }
        }
    }
}
