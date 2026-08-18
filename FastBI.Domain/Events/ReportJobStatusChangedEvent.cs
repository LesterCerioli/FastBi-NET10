using FastBI.Domain.Enums;

namespace FastBI.Domain.Events;

public record ReportJobStatusChangedEvent : DomainEvent
{
    public ReportJobStatus PreviousStatus { get; init; }
    public ReportJobStatus NewStatus { get; init; }
    public string? ErrorMessage { get; init; }
}