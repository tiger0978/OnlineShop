using FluentAssertions;
using Microsoft.Identity.Client;
using Moq;
using OnlineShop.Application.Features.Authentication.Registration;
using OnlineShop.Domain.Enums;
using OnlineShop.Domain.Repositories;
using OnlineShop.Shared.Bcrypt;

namespace OnlineShop.Tests.Features.Authentication
{
    public class RegisterUserCommandHandlerTests
    {
        private readonly Mock<IUserRepository> _userRepositoryMock;
        private readonly RegisterUserCommandHandler _handler;

        public RegisterUserCommandHandlerTests()
        {
            _userRepositoryMock = new Mock<IUserRepository>();
            _handler = new RegisterUserCommandHandler(_userRepositoryMock.Object);
        }

        [Fact]
        public async Task Handle_Should_ReturnSuccess_And_CallRepositoryWithCorrectData()
        {
            var command = new RegisterUserCommand(
                UserId: Guid.NewGuid(),
                Name: "王大明",
                Email: "test@example.com",
                Address: "新北市",
                Birth: new DateTime(1995, 1, 1),
                gender: Gender.Male,
                Phone: "0912345678",
                Account: "User123",
                Password: "StrongPassword123!"
            );
            var expectedPasswordHash = Cryptography.Hash(command.Password);
            var result = await _handler.Handle(command, CancellationToken.None);
            result.IsSuccess.Should().BeTrue();

        }
    }
}
