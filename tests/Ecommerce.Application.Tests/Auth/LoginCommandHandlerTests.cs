using Ecommerce.Domain.Exceptions;
using Ecommerce.Application.Common.Interfaces;
using Ecommerce.Application.Features.Auth.Commands.Login;
using Moq;

namespace Ecommerce.Application.Tests.Auth;

public class LoginCommandHandlerTests
{
    private readonly Mock<IIdentityService> _identityService = new();

    [Fact]
    public async Task Handle_WhenCredentialsAreValid_ShouldReturnToken()
    {
        _identityService
            .Setup(identityService => identityService.AuthenticateAsync("dev@martech.com", "Senha@123", It.IsAny<CancellationToken>()))
            .ReturnsAsync("jwt-token-fake");

        var handler = new LoginCommandHandler(_identityService.Object);

        var result = await handler.Handle(new LoginCommand("dev@martech.com", "Senha@123"), CancellationToken.None);

        Assert.Equal("jwt-token-fake", result.AccessToken);
        Assert.Equal("Bearer", result.TokenType);
    }

    [Fact]
    public async Task Handle_WhenCredentialsAreInvalid_ShouldThrowUnauthorized()
    {
        _identityService
            .Setup(identityService => identityService.AuthenticateAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((string?)null);

        var handler = new LoginCommandHandler(_identityService.Object);

        await Assert.ThrowsAsync<UnauthorizedException>(
            () => handler.Handle(new LoginCommand("dev@martech.com", "wrong-password"), CancellationToken.None));
    }
}
