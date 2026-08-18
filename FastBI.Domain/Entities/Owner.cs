namespace FastBI.Domain.Entities;

public class Owner
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    public Guid OrganizationId { get; private set; }
    public Guid UserId { get; private set; }
    public string? OwnerName { get; private set; }
    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;

    // Navigation properties
    public Organization Organization { get; private set; } = null!;
    public User User { get; private set; } = null!;

    private Owner() { } // EF Core

    public Owner(Guid organizationId, Guid userId, string? ownerName = null)
    {
        OrganizationId = organizationId;
        UserId = userId;
        OwnerName = ownerName;
    }

    public void UpdateOwnerName(string? ownerName)
    {
        OwnerName = ownerName;
        UpdatedAt = DateTime.UtcNow;
    }
}