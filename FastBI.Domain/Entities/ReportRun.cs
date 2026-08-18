using FastBI.Domain.Enums;
using FastBI.Domain.Events;
using System.Text.Json;

namespace FastBI.Domain.Entities;

public class ReportRun : AggregateRoot
{
    public override Guid Id { get; protected set; } = Guid.NewGuid();
    public Guid OrganizationId { get; private set; }
    public Guid? ScheduleId { get; private set; }
    public Guid? JobId { get; private set; }
    public ReportRunStatus Status { get; private set; } = ReportRunStatus.Scheduled;
    public ReportRunStage CurrentStage { get; private set; } = ReportRunStage.Scheduled;
    public DateTime? StageStartedAt { get; private set; }
    public JsonDocument? StageMetadata { get; private set; }
    public override DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;
    public DateTime? DeliveredAt { get; private set; }
    public string? ErrorDetails { get; private set; }

    // Navigation properties
    public Organization Organization { get; private set; } = null!;
    public ReportSchedule? Schedule { get; private set; }
    public ReportJob? Job { get; private set; }

    private ReportRun() { } // EF Core

    public ReportRun(Guid organizationId, Guid? scheduleId = null, Guid? jobId = null)
    {
        OrganizationId = organizationId;
        ScheduleId = scheduleId;
        JobId = jobId;
        
        AddDomainEvent(new ReportRunCreatedEvent
        {
            AggregateId = Id,
            OrganizationId = organizationId,
            ScheduleId = scheduleId,
            JobId = jobId
        });
    }

    private void AddStatusChangedEvent(ReportRunStatus previousStatus, ReportRunStatus newStatus, ReportRunStage currentStage, string? errorDetails = null)
    {
        AddDomainEvent(new ReportRunStatusChangedEvent
        {
            AggregateId = Id,
            PreviousStatus = previousStatus,
            NewStatus = newStatus,
            CurrentStage = currentStage,
            ErrorDetails = errorDetails
        });
    }

    public void StartStage(ReportRunStage stage, object? metadata = null)
    {
        var previousStatus = Status;
        CurrentStage = stage;
        StageStartedAt = DateTime.UtcNow;
        StageMetadata = metadata != null ? JsonDocument.Parse(JsonSerializer.Serialize(metadata)) : null;
        
        if (Status == ReportRunStatus.Scheduled)
        {
            Status = ReportRunStatus.Running;
        }
        SetUpdatedAt();
        AddStatusChangedEvent(previousStatus, Status, CurrentStage);
    }

    public void Complete()
    {
        var previousStatus = Status;
        Status = ReportRunStatus.Completed;
        CurrentStage = ReportRunStage.Delivered;
        DeliveredAt = DateTime.UtcNow;
        SetUpdatedAt();
        AddStatusChangedEvent(previousStatus, Status, CurrentStage);
    }

    public void Fail(string errorDetails)
    {
        var previousStatus = Status;
        Status = ReportRunStatus.Failed;
        CurrentStage = ReportRunStage.Failed;
        ErrorDetails = errorDetails;
        SetUpdatedAt();
        AddStatusChangedEvent(previousStatus, Status, CurrentStage, errorDetails);
    }

    public void Cancel()
    {
        var previousStatus = Status;
        Status = ReportRunStatus.Cancelled;
        SetUpdatedAt();
        AddStatusChangedEvent(previousStatus, Status, CurrentStage);
    }

    public void AwaitApproval()
    {
        var previousStatus = Status;
        Status = ReportRunStatus.AwaitingApproval;
        CurrentStage = ReportRunStage.Review;
        SetUpdatedAt();
        AddStatusChangedEvent(previousStatus, Status, CurrentStage);
    }

    public void Approve()
    {
        var previousStatus = Status;
        Status = ReportRunStatus.Completed;
        CurrentStage = ReportRunStage.Approved;
        SetUpdatedAt();
        AddStatusChangedEvent(previousStatus, Status, CurrentStage);
    }
}