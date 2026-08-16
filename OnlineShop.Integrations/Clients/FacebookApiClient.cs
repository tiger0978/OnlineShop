namespace OnlineShop.Integrations.Clients
{
    public class FacebookApiClient : IApiClient
    {
        public Task<TResponse> GetAsync<TResponse>(string endpoint, string accessToken = null, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<TResponse> PostAsync<TRequest, TResponse>(string endpoint, TRequest payload, string accessToken = null, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<TResponse> PostFormUrlEncodedAsync<TResponse>(string endpoint, Dictionary<string, string> formData, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
