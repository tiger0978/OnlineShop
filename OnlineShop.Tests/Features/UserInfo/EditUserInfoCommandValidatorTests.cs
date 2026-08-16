using FluentValidation.TestHelper;
using OnlineShop.Application.Features.Authentication.UserInfo;
using OnlineShop.Domain.Enums;

namespace OnlineShop.Tests.Features.UserInfo
{
    public class EditUserInfoCommandValidatorTests
    {
        private readonly EditUserInfoCommandValidator _validator;

        public EditUserInfoCommandValidatorTests()
        {
            _validator = new EditUserInfoCommandValidator();
        }

        [Fact]
        public void Should_Not_Have_Error_When_Only_UserId_Is_Provided_And_Others_Are_Null()
        {
            // Arrange：這是部分更新最常見的情境，只想觸發 Command，但不更新任何欄位
            var command = new EditUserInfoCommand(
                UserId: Guid.NewGuid(),
                Name: null, Email: null, Address: null, Birth: null, Gender: null, Phone: null
            );
            var result = _validator.TestValidate(command);
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void Should_Not_Have_Error_When_All_Fields_Are_Valid()
        {
            // Arrange：全部給予合法值
            var command = new EditUserInfoCommand(
                UserId: Guid.NewGuid(),
                Name: "王大明",
                Email: "test@example.com",
                Address: "新北市三重區",
                Birth: new DateTime(1995, 1, 1),
                Gender: Gender.Male, // 假設你的 Enum 名稱為 Gender
                Phone: "0912345678"
            );

            // Act
            var result = _validator.TestValidate(command);

            // Assert
            result.ShouldNotHaveAnyValidationErrors();
        }

        [Fact]
        public void Should_Have_Error_When_UserId_Is_Empty()
        {
            var command = new EditUserInfoCommand(Guid.Empty, null, null, null, null, null, null);
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.UserId);
        }

        [Theory]
        [InlineData("")] // 空字串
        [InlineData("這是一個超過五十個字元的名字這是一個超過五十個字元的名字這是一個超過五十個字元的名字這是一個超過五十個字元的名字")]
        public void Should_Have_Error_When_Name_Is_Invalid(string invalidName)
        {
            var command = new EditUserInfoCommand(Guid.NewGuid(), invalidName, null, null, null, null, null);
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.Name);
        }

        [Theory]
        [InlineData("")]
        [InlineData("invalid-email-format")]
        public void Should_Have_Error_When_Email_Is_Invalid(string invalidEmail)
        {
            var command = new EditUserInfoCommand(Guid.NewGuid(), null, invalidEmail, null, null, null, null);
            var result = _validator.TestValidate(command);
            result.ShouldHaveValidationErrorFor(x => x.Email);
        }

        [Fact]
        public void Should_Have_Error_When_Birth_Is_Invalid()
        {
            // 測試未來的日期
            var command = new EditUserInfoCommand(Guid.NewGuid(), null, null, null, DateTime.Today.AddDays(1), null, null);
            var result = _validator.TestValidate(command);

            result.ShouldHaveValidationErrorFor(x => x.Birth)
                  .WithErrorMessage("生日不能大於今天。");
        }
    }
}
