namespace oop_sample.Shared.Domain.Model.ValueObjects;
 
public record ProductId
{
    public Guid Id { get; init; } 
    /// <summary>
    /// Creates a new instance <see cref="ProductId"/>
    /// </summary>
    /// <param name="id"></param>
    /// <exception cref="ArgumentException"></exception>
    public ProductId (Guid id)
    {
        if (id == Guid.Empty)
            throw new ArgumentException($"{nameof(id)} cannot be an empty guid");
        Id = id;
    }
    /// <summary>
    /// Creates a new instace of <see cref="ProductId"/> containing a GUID value.
    /// </summary>
    /// <returns></returns>
    public static ProductId New() => new(Guid.NewGuid());
    /// <summary>
    /// Returns a string representation of the product identifier
    /// </summary>
    /// <returns></returns>
    public override string ToString() => Id.ToString();
}