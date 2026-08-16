using Microsoft.Extensions.DependencyInjection;
using OnlineShop.Integrations.Clients;
using OnlineShop.Integrations.Models;
using OnlineShop.Integrations.Models.Enums;

namespace OnlineShop.Integrations.Services
{
    public class LineAuthenticationService : IAuthenticationService
    {
        private readonly IApiClient _client;
        public LineAuthenticationService([FromKeyedServices(AuthenticationType.Line)] IApiClient client) 
        {
            _client = client;
        }
        public async Task<string> GetTokenAsync(TokenRequest tokenRequest)
        {
            var formData = new Dictionary<string, string>();
            formData.Add("client_id", tokenRequest.ClientId);
            formData.Add("client_secret", tokenRequest.ClientSecret);
            formData.Add("code", tokenRequest.Code);
            formData.Add("grant_type", tokenRequest.GranType);
            formData.Add("redirect_uri", tokenRequest.RedirectUri);
            var response = await _client.PostFormUrlEncodedAsync<string>("oauth2/v2.1/token", formData);
            return response;
        }

        public async Task<GetUserInfoResponse> GetUserInfoAsync(string accessToken)
        {
            return await _client.GetAsync<GetUserInfoResponse>("v2/profile", accessToken);
        }
    }
}
