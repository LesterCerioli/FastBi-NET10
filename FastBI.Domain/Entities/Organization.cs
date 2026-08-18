using FastBI.Domain.Events;

namespace FastBI.Domain.Entities;

public class Organization : AggregateRoot
{
    public override Guid Id { get; protected set; } = Guid.NewGuid();
    public string? Name { get; private set; }
    public string? Address { get; private set; }
    public string? CNPJ { get; private set; }
    public string? EIN { get; private set; }
    public override DateTime? CreatedAt { get; protected set; }
    public override DateTime? UpdatedAt { get; protected set; }
    public DateTime? DeletedAt { get; private set; }

    // Navigation properties
    public ICollection<User> Users { get; private set; } = new List<User>();
    public ICollection<Owner> Owners { get; private set; } = new List<Owner>();
    public ICollection<ReportJob> ReportJobs { get; private set; } = new List<ReportJob>();
    public ICollection<ReportRun> ReportRuns { get; private set; } = new List<ReportRun>();
    public ICollection<ReportSchedule> ReportSchedules { get; private set; } = new List<ReportSchedule>();

    private Organization() { } // EF Core

    public Organization(string? name = null, string? address = null, string? cnpj = null, string? ein = null)
    {
        Name = name;
        Address = address;
        CNPJ = cnpj;
        EIN = ein;
        
        AddDomainEvent(new OrganizationCreatedEvent
        {
            AggregateId = Id,
            Name = name,
            CNPJ = cnpj,
            EIN = ein
        });
    }

    public void UpdateName(string? name)
    {
        Name = name;
        SetUpdatedAt();
    }

    public void UpdateAddress(string? address)
    {
        Address = address;
        SetUpdatedAt();
    }

    public void UpdateCNPJ(string? cnpj)
    {
        CNPJ = cnpj;
        SetUpdatedAt();
    }

    public void UpdateEIN(string? ein)
    {
        EIN = ein;
        SetUpdatedAt();
    }

    public void SoftDelete()
    {
        DeletedAt = DateTime.UtcNow;
        SetUpdatedAt();
    }

    public void Restore()
    {
        DeletedAt = null;
        SetUpdatedAt();
    }

    public bool IsDeleted => DeletedAt.HasValue;
}