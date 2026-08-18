namespace FastBI.Domain.Entities;

public class Role
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid UserId { get; private set; }
    public string UserRole { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;

    // Navigation property
    public User User { get; private set; } = null!;

    private Role() { } // EF Core

    public Role(Guid userId, string userRole)
    {
        UserId = userId;
        UserRole = userRole;
    }

    public void UpdateRole(string userRole)
    {
        UserRole = userRole;
        UpdatedAt = DateTime.UtcNow;
    }
}