namespace FastBI.Domain.Entities;

public class AuthToken
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public string? ClientId { get; private set; }
    public string? JwtToken { get; private set; }
    public DateTime? ExpiresAt { get; private set; }
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;

    private AuthToken() { } // EF Core

    public AuthToken(string? clientId = null, string? jwtToken = null, DateTime? expiresAt = null)
    {
        ClientId = clientId;
        JwtToken = jwtToken;
        ExpiresAt = expiresAt;
    }

    public void UpdateToken(string jwtToken, DateTime expiresAt)
    {
        JwtToken = jwtToken;
        ExpiresAt = expiresAt;
        UpdatedAt = DateTime.UtcNow;
    }

    public bool IsExpired => ExpiresAt.HasValue && ExpiresAt.Value <= DateTime.UtcNow;
    
    public bool IsValid => !string.IsNullOrEmpty(JwtToken) && !IsExpired;
}