namespace FastBI.Domain.Entities;

public abstract class BaseEntity
{
    public virtual Guid Id { get; protected set; } = Guid.NewGuid();
    public virtual DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;
    public virtual DateTime UpdatedAt { get; protected set; } = DateTime.UtcNow;

    protected void SetUpdatedAt()
    {
        UpdatedAt = DateTime.UtcNow;
    }
}