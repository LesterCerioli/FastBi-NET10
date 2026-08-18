namespace FastBI.Domain.Events;

public record ReportScheduleCreatedEvent : DomainEvent
{
    public Guid OrganizationId { get; init; }
    public string Name { get; init; } = string.Empty;
    public string CronExpression { get; init; } = string.Empty;
}