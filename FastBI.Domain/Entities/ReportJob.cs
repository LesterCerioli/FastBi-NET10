using FastBI.Domain.Enums;
using FastBI.Domain.Events;

namespace FastBI.Domain.Entities;

public class ReportJob : AggregateRoot
{
    public override Guid Id { get; protected set; } = Guid.NewGuid();
    public Guid OrganizationId { get; private set; }
    public Guid? ScheduleId { get; private set; }
    public Guid? TemplateId { get; private set; }
    public ReportJobStatus Status { get; private set; } = ReportJobStatus.Queued;
    public ReportJobPriority Priority { get; private set; } = ReportJobPriority.Normal;
    public short AttemptCount { get; private set; } = 0;
    public short MaxAttempts { get; private set; } = 3;
    public DateTime? NextRetryAt { get; private set; }
    public string? ErrorMessage { get; private set; }
    public override DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;
    public DateTime? StartedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }

    // Navigation properties
    public Organization Organization { get; private set; } = null!;
    public ReportSchedule? Schedule { get; private set; }
    public ICollection<ReportRun> Runs { get; private set; } = new List<ReportRun>();

    private ReportJob() { } // EF Core

    public ReportJob(Guid organizationId, Guid? scheduleId = null, Guid? templateId = null, ReportJobPriority priority = ReportJobPriority.Normal, short maxAttempts = 3)
    {
        OrganizationId = organizationId;
        ScheduleId = scheduleId;
        TemplateId = templateId;
        Priority = priority;
        MaxAttempts = maxAttempts;
        
        AddDomainEvent(new ReportJobCreatedEvent
        {
            AggregateId = Id,
            OrganizationId = organizationId,
            ScheduleId = scheduleId,
            TemplateId = templateId
        });
    }

    private void AddStatusChangedEvent(ReportJobStatus previousStatus, ReportJobStatus newStatus, string? errorMessage = null)
    {
        AddDomainEvent(new ReportJobStatusChangedEvent
        {
            AggregateId = Id,
            PreviousStatus = previousStatus,
            NewStatus = newStatus,
            ErrorMessage = errorMessage
        });
    }

    public void StartProcessing()
    {
        var previousStatus = Status;
        Status = ReportJobStatus.Processing;
        StartedAt = DateTime.UtcNow;
        SetUpdatedAt();
        AddStatusChangedEvent(previousStatus, Status);
    }

    public void Complete()
    {
        var previousStatus = Status;
        Status = ReportJobStatus.Completed;
        CompletedAt = DateTime.UtcNow;
        SetUpdatedAt();
        AddStatusChangedEvent(previousStatus, Status);
    }

    public void Fail(string errorMessage)
    {
        var previousStatus = Status;
        Status = ReportJobStatus.Failed;
        ErrorMessage = errorMessage;
        CompletedAt = DateTime.UtcNow;
        SetUpdatedAt();
        AddStatusChangedEvent(previousStatus, Status, errorMessage);
    }

    public void Cancel()
    {
        var previousStatus = Status;
        Status = ReportJobStatus.Cancelled;
        CompletedAt = DateTime.UtcNow;
        SetUpdatedAt();
        AddStatusChangedEvent(previousStatus, Status);
    }

    public void IncrementAttempt(DateTime? nextRetryAt = null)
    {
        var previousStatus = Status;
        AttemptCount++;
        NextRetryAt = nextRetryAt;
        if (AttemptCount >= MaxAttempts)
        {
            Status = ReportJobStatus.Failed;
        }
        else
        {
            Status = ReportJobStatus.Queued;
        }
        SetUpdatedAt();
        AddStatusChangedEvent(previousStatus, Status);
    }

    public bool CanRetry => AttemptCount < MaxAttempts && Status == ReportJobStatus.Failed;
}