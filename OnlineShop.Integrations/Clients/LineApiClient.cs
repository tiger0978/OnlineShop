using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;

namespace OnlineShop.Integrations.Clients
{
    public class LineApiClient : IApiClient
    {
        private readonly HttpClient _httpClient;
        public LineApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<TResponse> GetAsync<TResponse>(string endpoint, string accessToken, CancellationToken cancellationToken = default)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, endpoint);
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            if (!string.IsNullOrEmpty(accessToken))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            }
            using var response = await _httpClient.SendAsync(request, cancellationToken);
            await EnsureSuccessAsync(response);
            var jsonString = await response.Content.ReadAsStringAsync(cancellationToken);
            var result = JsonConvert.DeserializeObject<TResponse>(jsonString);
            return result;
        }

        public async Task<TResponse> PostAsync<TRequest, TResponse>(string endpoint, TRequest payload, string accessToken CancellationToken cancellationToken = default)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, endpoint);
            if (!string.IsNullOrEmpty(accessToken))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            }
            var jsonContent = JsonConvert.SerializeObject(payload);
            request.Content = new StringContent(jsonContent, Encoding.UTF8, "application/json");
            using var response = await _httpClient.SendAsync(request, cancellationToken);
            await EnsureSuccessAsync(response);
            var jsonString = await response.Content.ReadAsStringAsync(cancellationToken);
            var result = JsonConvert.DeserializeObject<TResponse>(jsonString);
            return result;
        }

        // 這是專門用來對付 LINE / OAuth 換取 Token 必須使用 application/x-www-form-urlencoded 的核心
        public async Task<TResponse> PostFormUrlEncodedAsync<TResponse>(string endpoint,
            Dictionary<string, string> formData, CancellationToken cancellationToken = default)
        {
            using var request = new HttpRequestMessage(HttpMethod.Post, endpoint);
            request.Content = new FormUrlEncodedContent(formData);
            using var response = await _httpClient.SendAsync(request, cancellationToken);
            await EnsureSuccessAsync(response);
            var jsonString = await response.Content.ReadAsStringAsync(cancellationToken);
            var result = JsonConvert.DeserializeObject<TResponse>(jsonString);
            return result;
        }

        private async Task EnsureSuccessAsync(HttpResponseMessage response)
        {
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"API 呼叫失敗！狀態碼: {response.StatusCode}, 回傳內容: {errorContent}");
            }
        }
    }
}
