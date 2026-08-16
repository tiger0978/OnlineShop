using FluentValidation;
using MediatR;
using OnlineShop.Application.Commons.Models;
using OnlineShop.Domain.Repositories;
using OnlineShop.Shared.Bcrypt;

namespace OnlineShop.Application.Features.Authentication.UserInfo
{
    public record EditLocalUserPasswordCommand(Guid AccountId, string Password) : IRequest<Result>;

    public class EditLocalUserPasswordCommandValidator : AbstractValidator<EditLocalUserPasswordCommand>
    {
        public EditLocalUserPasswordCommandValidator()
        {
            RuleFor(x => x.AccountId)
                .NotEmpty().WithMessage("帳號 ID 不能為空。");
            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("密碼不能為空。")
                .MinimumLength(8).WithMessage("密碼長度至少需 8 碼。")
                .Matches("[A-Z]").WithMessage("密碼必須包含至少一個大寫字母。")
                .Matches("[a-z]").WithMessage("密碼必須包含至少一個小寫字母。")
                .Matches("[0-9]").WithMessage("密碼必須包含至少一個數字。")
                .Matches("[^a-zA-Z0-9]").WithMessage("密碼必須包含至少一個特殊符號 (例如 !@#$%)。");
        }
    }


    public class EditLocalUserPasswordCommandHandler : IRequestHandler<EditLocalUserPasswordCommand, Result>
    {
        private readonly IUserRepository _userRepository;
        public EditLocalUserPasswordCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        public async Task<Result> Handle(EditLocalUserPasswordCommand request, CancellationToken cancellationToken)
        {
            var accountDomain = await _userRepository.GetAccountByUserAccountIdAsync(request.AccountId);
            var password = Cryptography.Hash(request.Password);
            accountDomain.EditPassword(password);
            await _userRepository.EditUserAccountPasswordAsync(accountDomain);
            return Result.Success();
        }
    }
}
