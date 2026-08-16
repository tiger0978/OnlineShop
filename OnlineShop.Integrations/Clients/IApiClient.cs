namespace OnlineShop.Integrations.Clients
{
    public interface IApiClient
    {
        Task<TResponse> GetAsync<TResponse>(string endpoint, string accessToken = null, CancellationToken cancellationToken = default);
        Task<TResponse> PostAsync<TRequest, TResponse>(string endpoint, TRequest payload, string accessToken = null, CancellationToken cancellationToken = default);
        Task<TResponse> PostFormUrlEncodedAsync<TResponse>(string endpoint, Dictionary<string, string> formData, CancellationToken cancellationToken = default);
    }
}
