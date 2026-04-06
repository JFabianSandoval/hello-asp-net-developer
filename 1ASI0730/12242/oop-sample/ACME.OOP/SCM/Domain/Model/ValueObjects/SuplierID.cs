namespace oop_sample.SCM.Domain.Model.ValueObjects;
/// <summary>
/// Represents a supplier identifier value object in the Supply Chain Management (SCM) bounded context
/// </summary>
public record SupplierID
{
    public string Identifier { get; init; }

    /// <summary>
    /// Creates a new instance of <see cref="SupplierID"/>
    /// </summary>
    /// <param name="identifier">The unique identifier for the supplier. It should not be null, empty, or whitespace. </param>
    /// <exception cref="ArgumentException"></exception>
    public SupplierID(string identifier)
    {
        if(string.IsNullOrWhiteSpace(identifier))
            throw new ArgumentException("Supplier ID cannot be null or whitespace.", nameof(identifier));
        Identifier=identifier;
    }
}
