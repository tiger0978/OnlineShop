using FluentValidation;
using MediatR;
using OnlineShop.Application.Commons.Models;
using OnlineShop.Domain.Enums;
using OnlineShop.Domain.Repositories;

namespace OnlineShop.Application.Features.Authentication.UserInfo
{
    public record EditUserInfoCommand(Guid UserId, string? Name, string? Email, string? Address, DateTime? Birth, Gender? Gender,
            string? Phone) : IRequest<Result>;

    public class EditUserInfoCommandValidator : AbstractValidator<EditUserInfoCommand>
    {
        public EditUserInfoCommandValidator()
        {
            // 1. UserId 是必要條件，不能為 Guid.Empty
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("用戶 ID 不能為空。");

            // 2. Name 驗證：如果有傳入，則不能是空白字串，且有長度限制
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("姓名不能為空白。")
                .MaximumLength(50).WithMessage("姓名長度不能超過 50 個字元。")
                .When(x => x.Name != null); // 只有當 Name 不是 null 時才執行上述驗證

            // 3. Email 驗證：如果有傳入，格式必須正確
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("信箱不能為空白。")
                .EmailAddress().WithMessage("信箱格式不正確。")
                .When(x => x.Email != null);

            // 4. Phone 驗證：如果有傳入，必須符合台灣手機格式 (09xxxxxxxx)
            RuleFor(x => x.Phone)
                .Matches(@"^09\d{8}$").WithMessage("手機號碼格式不正確。")
                .When(x => !string.IsNullOrEmpty(x.Phone));

            // 5. Birth 驗證：如果有傳入，不能是未來的日期，且年份要合理
            RuleFor(x => x.Birth)
                .LessThan(DateTime.Today).WithMessage("生日不能大於今天。")
                .GreaterThan(new DateTime(1900, 1, 1)).WithMessage("生日年份不合理。")
                .When(x => x.Birth.HasValue);

            // 6. Address 驗證：如果有傳入，限制字數避免資料庫爆掉
            RuleFor(x => x.Address)
                .MaximumLength(200).WithMessage("地址長度不能超過 200 個字元。")
                .When(x => x.Address != null);

            // 7. Gender 驗證：如果有傳入，必須是 Enum 裡面有定義的值
            RuleFor(x => x.Gender)
                .IsInEnum().WithMessage("選擇的性別不存在。")
                .When(x => x.Gender.HasValue);
        }
    }
    public class EditUserCommandHandler : IRequestHandler<EditUserInfoCommand, Result>
    {
        private readonly IUserRepository _userRepository;
        public EditUserCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }
        public async Task<Result> Handle(EditUserInfoCommand request, CancellationToken cancellationToken)
        {
            var userDomain = await _userRepository.GetUserByIdAsync(request.UserId);
            userDomain.UpdateProfile(request.Name, request.Email, request.Address, request.Phone, request.Birth, request.Gender);
            await _userRepository.EditUserInfoAsync(userDomain);
            return Result.Success();
        }
    }
}
