using OnlineShop.Integrations.Models;

namespace OnlineShop.Integrations.Services
{
    public interface IAuthenticationService
    {
        Task<string> GetTokenAsync(TokenRequest tokenRequest);
        Task<GetUserInfoResponse> GetUserInfoAsync(string accessToken);
    }
}
