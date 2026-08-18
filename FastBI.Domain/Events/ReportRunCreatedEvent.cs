using FastBI.Domain.Enums;

namespace FastBI.Domain.Events;

public record ReportRunCreatedEvent : DomainEvent
{
    public Guid OrganizationId { get; init; }
    public Guid? ScheduleId { get; init; }
    public Guid? JobId { get; init; }
}