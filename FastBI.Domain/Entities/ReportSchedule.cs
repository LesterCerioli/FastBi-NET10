using FastBI.Domain.Enums;
using FastBI.Domain.Events;

namespace FastBI.Domain.Entities;

public class ReportSchedule : AggregateRoot
{
    public override Guid Id { get; protected set; } = Guid.NewGuid();
    public Guid OrganizationId { get; private set; }
    public Guid? TemplateId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string CronExpression { get; private set; } = string.Empty;
    public string Timezone { get; private set; } = "UTC";
    public ExportFormat ExportFormat { get; private set; } = ExportFormat.Pdf;
    public string Language { get; private set; } = "en";
    public Guid? DistributionListId { get; private set; }
    public bool IsActive { get; private set; } = true;
    public DateTime? NextRunAt { get; private set; }
    public DateTime? LastRunAt { get; private set; }
    public override DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;
    public override DateTime UpdatedAt { get; protected set; } = DateTime.UtcNow;

    // Navigation properties
    public Organization Organization { get; private set; } = null!;
    public ICollection<ReportJob> Jobs { get; private set; } = new List<ReportJob>();
    public ICollection<ReportRun> Runs { get; private set; } = new List<ReportRun>();

    private ReportSchedule() { } // EF Core

    public ReportSchedule(Guid organizationId, string name, string cronExpression, 
        string timezone = "UTC", ExportFormat exportFormat = ExportFormat.Pdf, 
        string language = "en", Guid? templateId = null, Guid? distributionListId = null)
    {
        OrganizationId = organizationId;
        Name = name;
        CronExpression = cronExpression;
        Timezone = timezone;
        ExportFormat = exportFormat;
        Language = language;
        TemplateId = templateId;
        DistributionListId = distributionListId;
        
        AddDomainEvent(new ReportScheduleCreatedEvent
        {
            AggregateId = Id,
            OrganizationId = organizationId,
            Name = name,
            CronExpression = cronExpression
        });
    }

    public void UpdateDetails(string name, string cronExpression, string timezone, 
        ExportFormat exportFormat, string language, Guid? templateId = null, Guid? distributionListId = null)
    {
        Name = name;
        CronExpression = cronExpression;
        Timezone = timezone;
        ExportFormat = exportFormat;
        Language = language;
        TemplateId = templateId;
        DistributionListId = distributionListId;
        SetUpdatedAt();
    }

    public void Activate()
    {
        IsActive = true;
        SetUpdatedAt();
    }

    public void Deactivate()
    {
        IsActive = false;
        SetUpdatedAt();
    }

    public void RecordRun(DateTime runAt)
    {
        LastRunAt = runAt;
        SetUpdatedAt();
    }

    public void SetNextRun(DateTime? nextRunAt)
    {
        NextRunAt = nextRunAt;
        SetUpdatedAt();
    }
}