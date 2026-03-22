namespace Telebill.Dto.Auth;

public class LoginResponseDto
{
    public string Token { get; set; } = string.Empty;

    public DateTime ExpiresAt { get; set; }

    public int UserId { get; set; }

    public string Email { get; set; } = string.Empty;

    /// <summary>Same as <see cref="FullName"/>; included for compatibility with trainer-style responses.</summary>
    public string Name { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;
}
