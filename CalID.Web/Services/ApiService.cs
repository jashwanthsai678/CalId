using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace CalID.Web.Services
{
    public class ApiService
    {
        private readonly HttpClient _http;
        private readonly IConfiguration _config;

        public ApiService(HttpClient http, IConfiguration config)
        {
            _http = http;
            _config = config;
            _http.BaseAddress = new Uri(_config["ApiBaseUrl"]);
        }

        public async Task<HttpResponseMessage> PostAsync(string url, object data, string token = null)
        {
            var json = JsonSerializer.Serialize(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            if (token != null)
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);

            return await _http.PostAsync(url, content);
        }

        public async Task<T> GetAsync<T>(string url, string token = null)
        {
            if (token != null)
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);

            var response = await _http.GetStringAsync(url);
            return JsonSerializer.Deserialize<T>(response);
        }
    }
}
