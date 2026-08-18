using FastBI.Domain.Enums;

namespace FastBI.Domain.Events;

public record ReportRunStatusChangedEvent : DomainEvent
{
    public ReportRunStatus PreviousStatus { get; init; }
    public ReportRunStatus NewStatus { get; init; }
    public ReportRunStage CurrentStage { get; init; }
    public string? ErrorDetails { get; init; }
}