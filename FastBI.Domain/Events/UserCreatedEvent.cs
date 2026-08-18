namespace FastBI.Domain.Events;

public record UserCreatedEvent : DomainEvent
{
    public string Email { get; init; } = string.Empty;
    public string? Name { get; init; }
    public Guid? OrganizationId { get; init; }
}