using FluentAssertions;
using Moq;
using OnlineShop.Application.Features.Authentication.UserInfo;
using OnlineShop.Domain.Aggregates.Authentication;
using OnlineShop.Domain.Enums;
using OnlineShop.Domain.Repositories;

namespace OnlineShop.Tests.Features.UserInfo
{
    public class EditUserInfoCommandHandlerTests
    {
        private readonly Mock<IUserRepository> _userRepositoryMock;
        private readonly EditUserCommandHandler _handler;

        public EditUserInfoCommandHandlerTests()
        {
            _userRepositoryMock = new Mock<IUserRepository>();
            _handler = new EditUserCommandHandler(_userRepositoryMock.Object);
        }

        [Fact]
        public async Task Handle_Should_ReturnSuccess_And_SaveUpdatedProfile()
        {
            var userId = Guid.NewGuid();
            var command = new EditUserInfoCommand(
                UserId: userId,
                Name: "新名字",
                Email: "new@example.com",
                Address: "新地址",
                Birth: new DateTime(1990, 1, 1),
                Gender: Gender.Female,
                Phone: "0987654321"
            );

            // 假造一個資料庫撈出來的 Domain Model (若建構子為 private，請參考前面的反射或 internal 解法)
            var mockUserDomain = User.Load(userId, "舊名", "TEST@gmail.com", null, null, null, null, false, null, null);

            _userRepositoryMock
                .Setup(repo => repo.GetUserByIdAsync(userId))
                .ReturnsAsync(mockUserDomain);

            var result = await _handler.Handle(command, CancellationToken.None);
            result.IsSuccess.Should().BeTrue();
            Assert.True(result.IsSuccess);

            // 2. 驗證 Repository 被正確呼叫
            _userRepositoryMock.Verify(repo => repo.GetUserByIdAsync(userId), Times.Once);
            _userRepositoryMock.Verify(repo => repo.EditUserInfoAsync(mockUserDomain), Times.Once);

            mockUserDomain.Name.Equals("新名字");
            mockUserDomain.Email.Equals("example");
        }
    }
}
