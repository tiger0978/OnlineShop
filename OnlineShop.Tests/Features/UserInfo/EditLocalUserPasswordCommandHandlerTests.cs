using FluentAssertions;
using Moq;
using OnlineShop.Application.Features.Authentication.Registration;
using OnlineShop.Application.Features.Authentication.UserInfo;
using OnlineShop.Domain.Aggregates.Authentication;
using OnlineShop.Domain.Enums;
using OnlineShop.Domain.Repositories;
using OnlineShop.Infrastructure.Repositories.Authentication;
using OnlineShop.Shared.Bcrypt;

namespace OnlineShop.Tests.Features.UserInfo
{
    public class EditLocalUserPasswordCommandHandlerTests
    {
        private readonly Mock<IUserRepository> _userRepositoryMock;
        private readonly EditLocalUserPasswordCommandHandler _handler;

        public EditLocalUserPasswordCommandHandlerTests()
        {
            _userRepositoryMock = new Mock<IUserRepository>();
            _handler = new EditLocalUserPasswordCommandHandler(_userRepositoryMock.Object);
        }

        [Fact]
        public async Task Handle_Should_ReturnSuccess_And_SaveUpdatedAccount()
        {
            var accountId = Guid.NewGuid();
            var mockAccountDomain = Account.Load(accountId, Guid.NewGuid(), "TEST123", "OldStrongP@ss123", "Test", "TEST",
                null, null, null, null, false, null);
            _userRepositoryMock
                .Setup(repo => repo.GetAccountByUserAccountIdAsync(accountId))
                .ReturnsAsync(mockAccountDomain);
            var command = new EditLocalUserPasswordCommand(accountId, "NewStrongP@ss123");
            var expectedHash = Cryptography.Hash(command.Password);
            var result = await _handler.Handle(command, CancellationToken.None);
            result.IsSuccess.Should().BeTrue();
            mockAccountDomain.Password.Equals(expectedHash);

            _userRepositoryMock.Verify(repo => repo.GetAccountByUserAccountIdAsync(accountId), Times.Once);
            _userRepositoryMock.Verify(repo => repo.EditUserAccountPasswordAsync(mockAccountDomain), Times.Once);
        }
    }
}
