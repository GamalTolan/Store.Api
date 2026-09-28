namespace Store.Domain.Entities;

public abstract class BaseEntity
{
    public Guid Id { get; protected set; }
    public DateTime CreatedAt { get; protected set; }
    public DateTime? UpdatedAt { get; protected set; }
    public bool IsDeleted { get; private set; }
    public void MarkAsDeleted()
    {
        IsDeleted = true;
        UpdatedAt = DateTime.Now;
    }

}
