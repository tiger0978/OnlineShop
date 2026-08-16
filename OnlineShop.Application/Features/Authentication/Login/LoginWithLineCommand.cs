using MediatR;
using OnlineShop.Integrations.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShop.Application.Features.Authentication.Login
{
    public record LoginWithLineCommand(string code) : IRequest;
    public class LoginWithLineCommandHandler : IRequestHandler<LoginWithLineCommand>
    {
        private readonly IAuthenticationService _authenticationService;
        public LoginWithLineCommandHandler(IAuthenticationService authenticationService) 
        {
            _authenticationService = authenticationService;
        }
        public async Task Handle(LoginWithLineCommand request, CancellationToken cancellationToken)
        {
            await _authenticationService.GetTokenAsync()
        }
    }

}
