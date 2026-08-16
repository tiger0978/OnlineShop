using FluentValidation;
using MediatR;
using OnlineShop.Application.Commons.Models;
using OnlineShop.Domain.Aggregates.Authentication;
using OnlineShop.Domain.Enums;
using OnlineShop.Domain.Repositories;
using OnlineShop.Shared.Bcrypt;
namespace OnlineShop.Application.Features.Authentication.Registration
{
    public record RegisterUserCommand(Guid UserId, string Name,string Email, string? Address, DateTime? Birth, Gender? gender,
        string? Phone, string Account, string Password) :IRequest<Result>;

    public class RegisterUserCommandValidator : AbstractValidator<RegisterUserCommand>
    {
        public RegisterUserCommandValidator()
        {
            // 針對 Password 的驗證邏輯
            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("密碼不能為空。")
                .MinimumLength(8).WithMessage("密碼長度至少需 8 碼。")
                .Matches("[A-Z]").WithMessage("密碼必須包含至少一個大寫字母。")
                .Matches("[a-z]").WithMessage("密碼必須包含至少一個小寫字母。")
                .Matches("[0-9]").WithMessage("密碼必須包含至少一個數字。")
                .Matches("[^a-zA-Z0-9]").WithMessage("密碼必須包含至少一個特殊符號 (例如 !@#$%)。");

            // 順便幫你補上註冊時常見的其他欄位驗證
            RuleFor(x => x.Account)
                .NotEmpty().WithMessage("帳號不能為空。")
                .MinimumLength(5).WithMessage("帳號長度至少需 5 碼。");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("信箱不能為空。")
                .EmailAddress().WithMessage("信箱格式不正確。");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("姓名不能為空。");

            RuleFor(x => x.Phone)
                .Matches(@"^09\d{8}$").WithMessage("手機號碼格式不正確。")
                .When(x => !string.IsNullOrEmpty(x.Phone)); // 只有當有填寫 Phone 時才驗證
        }
    }
    public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, Result>
    {
        private readonly IUserRepository _userRepository;
        public RegisterUserCommandHandler(IUserRepository userRepository) 
        {
            _userRepository = userRepository;
        }
        public async Task<Result> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
        {
            var password = Cryptography.Hash(request.Password);
            var user = User.RegisterWithLocalAccount
                (
                    request.Name,
                    request.Email,
                    request.Account,
                    password,
                    request.Address,
                    request.gender,
                    request.Phone,
                    request.Birth
                );
            await _userRepository.CreateLocalUserAsync(user);
            return Result.Success();
        }
    }
}
