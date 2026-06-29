namespace Ecommerce.Application.Features.Auth.Commands.Login;

public record LoginResponse(string AccessToken, string TokenType = "Bearer");
