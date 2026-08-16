using MediatR;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Application.Commons.Models;
using OnlineShop.Application.Features.Authentication.UserInfo;

namespace OnlineShop.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly IMediator _mediator;

        // 從 DI 容器注入 IMediator (或 ISender)
        public UsersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// 編輯使用者資訊
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPut("user")]
        public async Task<Result> UpdateUserAsync([FromBody] EditUserInfoCommand command)
        {
            return await _mediator.Send(command);
        }

        /// <summary>
        /// 修改使用者帳號密碼
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HttpPut("user/password")]
        public async Task<Result> UpdatePasswordAsync([FromBody] EditLocalUserPasswordCommand command)
        {
            return await _mediator.Send(command);
        }
    }
}
