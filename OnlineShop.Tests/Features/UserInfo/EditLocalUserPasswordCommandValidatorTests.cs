using FluentValidation.TestHelper;
using OnlineShop.Application.Features.Authentication.UserInfo;

namespace OnlineShop.Tests.Features.UserInfo
{
    public class EditLocalUserPasswordCommandValidatorTests
    {
        private readonly EditLocalUserPasswordCommandValidator _validator;

        public EditLocalUserPasswordCommandValidatorTests()
        {
            _validator = new EditLocalUserPasswordCommandValidator();
        }

        [Fact]
        public void Should_Not_Have_Error_When_Command_Is_Valid()
        {
            var command = new EditLocalUserPasswordCommand(
                AccountId: Guid.NewGuid(),
                Password: "StrongP@ssword123"
            );
            var result = _validator.TestValidate(command);
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void Should_Have_Error_When_AccountId_Is_Empty()
        {
            var command = new EditLocalUserPasswordCommand(Guid.Empty, "StrongP@ssword123");
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.AccountId)
                  .WithErrorMessage("帳號 ID 不能為空。");
        }

        [Theory] // 使用 Theory 可以一次傳入多組錯誤的密碼來測試
        [InlineData("Short1!")]          // 長度不足 8 碼
        [InlineData("strongp@ss123")]    // 缺乏大寫字母
        [InlineData("STRONGP@SS123")]    // 缺乏小寫字母
        [InlineData("StrongP@ssword")]   // 缺乏數字
        [InlineData("StrongPassword123")]// 缺乏特殊符號
        public void Should_Have_Error_When_Password_Fails_Complexity_Rules(string invalidPassword)
        {
            var command = new EditLocalUserPasswordCommand(Guid.NewGuid(), invalidPassword);
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.Password);
        }
    }
}
