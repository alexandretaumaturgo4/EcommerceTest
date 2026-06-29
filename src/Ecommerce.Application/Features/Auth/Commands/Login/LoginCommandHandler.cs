using Ecommerce.Domain.Exceptions;
using Ecommerce.Application.Common.Interfaces;
using MediatR;

namespace Ecommerce.Application.Features.Auth.Commands.Login;

public class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResponse>
{
    private readonly IIdentityService _identityService;

    public LoginCommandHandler(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<LoginResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var token = await _identityService.AuthenticateAsync(request.Username, request.Password, cancellationToken)
            ?? throw new UnauthorizedException("Invalid username or password.");

        return new LoginResponse(token);
    }
}
