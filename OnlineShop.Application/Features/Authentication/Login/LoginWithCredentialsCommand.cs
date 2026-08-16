using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShop.Application.Features.Authentication.Login
{
    public record LoginWithCredentialsCommand(string Account, string Password) : IRequest<LoginWithCredentialsResponse>;
    public record LoginWithCredentialsResponse(string accessToken, string refeshToken);
    public class LoginWithCredentialsCommandHandler : IRequestHandler<LoginWithCredentialsCommand, LoginWithCredentialsResponse> 
    {
        public LoginWithCredentialsCommandHandler() { }
        public Task<LoginWithCredentialsResponse> Handle(LoginWithCredentialsCommand request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
