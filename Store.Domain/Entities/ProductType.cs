namespace Store.Domain.Entities;

public class ProductType : BaseEntity
{
    public string Name { get; private set; } = null!;
    public ICollection<Product> Products { get; private set; } = [];

    private ProductType()
    {
    }

    public static ProductType Create(Guid id ,string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new AbandonedMutexException("Name is is required.");
        if (id == Guid.Empty)
            throw new ArgumentException("Id is required", nameof(id));
        return new() { Id = id, Name = name };
    }
    
}
