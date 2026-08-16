using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShop.Application.Features.Authentication.Login
{
    public record LoginWithFacebookCommand() : IRequest<LoginWithFacebookResponse>;
    public record LoginWithFacebookResponse();
    public class LoginWithFacebookCommandHandler : IRequestHandler<LoginWithFacebookCommand, LoginWithFacebookResponse>
    {
        public LoginWithFacebookCommandHandler() { }
        public Task<LoginWithFacebookResponse> Handle(LoginWithFacebookCommand request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
