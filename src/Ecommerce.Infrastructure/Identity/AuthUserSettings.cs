namespace Ecommerce.Infrastructure.Identity;

public class AuthUserSettings
{
    public const string SectionName = "Auth";

    public string Username { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public string Role { get; init; } = "Admin";
}
