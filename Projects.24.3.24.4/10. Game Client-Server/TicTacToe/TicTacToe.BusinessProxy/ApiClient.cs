using System;
using System.Net.Http;
using System.Net.Http.Json;

namespace TicTacToe.BusinessProxy
{
    /// <summary>
    /// Обёртка над HttpClient: синхронные вызовы сервера и понятные сообщения об ошибках.
    /// </summary>
    public class ApiClient
    {
        private readonly HttpClient _http;

        public ApiClient(string serverUrl)
            : this(new HttpClient { BaseAddress = new Uri(serverUrl.EndsWith("/") ? serverUrl : serverUrl + "/"), Timeout = TimeSpan.FromSeconds(10) })
        {
        }

        /// <summary>
        /// Для тестов: можно передать HttpClient с подставным обработчиком вместо настоящего сервера.
        /// </summary>
        public ApiClient(HttpClient http)
        {
            _http = http;
            ServerUrl = http.BaseAddress?.ToString();
        }

        public string ServerUrl { get; }

        public T Get<T>(string path) => Send<T>(() => _http.GetAsync(path));

        public T Post<T>(string path, object body) => Send<T>(() => _http.PostAsJsonAsync(path, body));

        private T Send<T>(Func<System.Threading.Tasks.Task<HttpResponseMessage>> request)
        {
            HttpResponseMessage response;
            try
            {
                // HttpClient не возвращается в поток окна, поэтому ожидание здесь не блокирует WPF намертво
                response = request().GetAwaiter().GetResult();
            }
            catch (Exception ex) when (ex is HttpRequestException || ex is System.Threading.Tasks.TaskCanceledException)
            {
                throw new InvalidOperationException($"Сервер {ServerUrl} недоступен. Запустите TicTacToe.WebApi.", ex);
            }

            using (response)
            {
                if (!response.IsSuccessStatusCode)
                {
                    var text = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                    if ((int)response.StatusCode == 400 && !string.IsNullOrWhiteSpace(text))
                    {
                        throw new ArgumentException(text);
                    }

                    throw new InvalidOperationException($"Сервер ответил {(int)response.StatusCode}: {text}");
                }

                return response.Content.ReadFromJsonAsync<T>().GetAwaiter().GetResult();
            }
        }
    }
}
