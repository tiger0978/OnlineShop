using OnlineShop.Integrations.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShop.Integrations.Services
{
    internal class FacebookeAuthenticationService : IAuthenticationService
    {
        public Task<string> GetTokenAsync(TokenRequest tokenRequest)
        {
            throw new NotImplementedException();
        }

        public Task<GetUserInfoResponse> GetUserInfoAsync(string accessToken)
        {
            throw new NotImplementedException();
        }
    }
}
