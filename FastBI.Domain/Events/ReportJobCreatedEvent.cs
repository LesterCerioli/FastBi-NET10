namespace FastBI.Domain.Events;

public record ReportJobCreatedEvent : DomainEvent
{
    public Guid OrganizationId { get; init; }
    public Guid? ScheduleId { get; init; }
    public Guid? TemplateId { get; init; }
}