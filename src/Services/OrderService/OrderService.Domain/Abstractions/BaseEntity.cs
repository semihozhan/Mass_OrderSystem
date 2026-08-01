namespace OrderService.Domain.Abstractions;

public abstract class BaseEntity
{
    public Guid Id { get; protected set; }

    protected BaseEntity()
    {
    }

    protected BaseEntity(Guid id)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException(
                "Entity id cannot be empty.",
                nameof(id));
        }

        Id = id;
    }
}