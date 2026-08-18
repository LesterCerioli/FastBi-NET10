namespace FastBI.Domain.Events;

public record OrganizationCreatedEvent : DomainEvent
{
    public string? Name { get; init; }
    public string? CNPJ { get; init; }
    public string? EIN { get; init; }
}