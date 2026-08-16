using MediatR;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Application.Commons.Models;
using OnlineShop.Application.Features.Authentication.Registration;

namespace OnlineShop.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthenticationController : ControllerBase
    {
        private readonly IMediator _mediator;

        // 從 DI 容器注入 IMediator (或 ISender)
        public AuthenticationController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// 註冊本地使用者
        /// </summary>
        [HttpPost("register")]
        public async Task<Result> RegisterLocalUser([FromBody] RegisterUserCommand command)
        {
            return await _mediator.Send(command);
        }
    }
}
