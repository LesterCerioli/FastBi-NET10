using FastBI.Domain.Enums;
using FastBI.Domain.Events;

namespace FastBI.Domain.Entities;

public class User : AggregateRoot
{
    public override Guid Id { get; protected set; } = Guid.NewGuid();
    public Guid? OrganizationId { get; private set; }
    public string? Name { get; private set; }
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public string? Role { get; private set; }
    public override DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;
    public override DateTime UpdatedAt { get; protected set; } = DateTime.UtcNow;
    public DateTime? DeletedAt { get; private set; }

    // Navigation properties
    public Organization? Organization { get; private set; }
    public Owner? Owner { get; private set; }
    public Role? UserRole { get; private set; }

    private User() { } // EF Core

    public User(string email, string passwordHash, string? name = null, string? role = null, Guid? organizationId = null)
    {
        Email = email;
        PasswordHash = passwordHash;
        Name = name;
        Role = role;
        OrganizationId = organizationId;
        
        AddDomainEvent(new UserCreatedEvent
        {
            AggregateId = Id,
            Email = email,
            Name = name,
            OrganizationId = organizationId
        });
    }

    public void UpdateName(string? name)
    {
        Name = name;
        SetUpdatedAt();
    }

    public void UpdateRole(string? role)
    {
        Role = role;
        SetUpdatedAt();
    }

    public void UpdateOrganization(Guid? organizationId)
    {
        OrganizationId = organizationId;
        SetUpdatedAt();
    }

    public void SoftDelete()
    {
        DeletedAt = DateTime.UtcNow;
        SetUpdatedAt();
    }

    public void Restore()
    {
        DeletedAt = null;
        SetUpdatedAt();
    }

    public bool IsDeleted => DeletedAt.HasValue;
}