namespace oop_sample.Shared.Domain.ValueObjects;
/// <summary>
/// Represents an international physical address value object.
/// </summary>
public record Address
{
    public string Street;
    public string Number;
    public string City;
    public string StateOrRegion;
    public string PostalCode;
    public string Country;

    /// <summary>
    /// Creates a new instances of <see cref="Address"/>
    /// </summary>
    /// <param name="street">The address street, which must be null or blank </param>
    /// <param name="number">The address street, which must be null or blank</param>
    /// <param name="city">The address street, which must be null or blank</param>
    /// <param name="stateOrRegion"></param>
    /// <param name="postalCode">The address street, which must be null or blank</param>
    /// <param name="country">The address street, which must be null or blank</param>
    /// <exception cref="ArgumentException"></exception>
    
    public Address(string street, string number, string city, string? stateOrRegion, string postalCode, string country)
    {
        if(string.IsNullOrWhiteSpace(street)) throw new ArgumentException("Street cannot be null or empty");
        if(string.IsNullOrWhiteSpace(number)) throw new ArgumentException("Number cannot be null or empty");
        if(string.IsNullOrWhiteSpace(city)) throw new ArgumentException("City cannot be null or empty");
        if(string.IsNullOrWhiteSpace(postalCode)) throw new ArgumentException("PostalCode cannot be null or empty");
        if(string.IsNullOrWhiteSpace(country)) throw new ArgumentException("Country cannot be null or empty");
        Street = street;
        Number = number;
        City = city;
        StateOrRegion = stateOrRegion;
        PostalCode = postalCode;
        Country = country;
    }
    /// <summary>
    /// Returns the string representation of the address in the format: "Street, Number, City, StateOrRegion, PostalCode, Country".
    /// </summary>
    /// <returns></returns>
    public override string ToString() => $"{Street}, {Number}, {City}, {StateOrRegion}, {PostalCode}, {Country}";
    
}