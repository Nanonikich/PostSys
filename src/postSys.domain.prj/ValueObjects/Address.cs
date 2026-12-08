using CSharpFunctionalExtensions;

namespace PostSys.Domain.ValueObjects;

/// <summary>Объект значения.</summary>
public class Address : ValueObject
{
    /// <summary>Город.</summary>
    public string City { get; }

    /// <summary>Улица.</summary>
    public string Street { get; }

    /// <summary>Дом/строение.</summary>
    public string Building { get; }

    /// <summary>Квартира.</summary>
    public string? Apartment { get; }

    /// <summary>Долгота.</summary>
    public int Longitude { get; }

    /// <summary>Широта.</summary>
    public int Latitude { get; }

    private Address(
        string city,
        string street,
        string building,
        string? apartment,
        int longitude,
        int latitude)
    {
        City = city;
        Street = street;
        Building = building;
        Apartment = apartment;
        Longitude = longitude;
        Latitude = latitude;
    }

	/// <summary>Создаёт адрес доставки.</summary>
	/// <param name="city">Город</param>
	/// <param name="street">Улица</param>
	/// <param name="building">Дом/Строение</param>
	/// <param name="apartment">Квартира</param>
	/// <param name="longitude">Долгота</param>
	/// <param name="latitude">Широта</param>
	/// <returns>Адрес доставки</returns>
	public static Result<Address> Create(
        string city,
        string street,
        string building,
        string? apartment,
        int longitude,
        int latitude)
    {
        if (string.IsNullOrWhiteSpace(city))
            return Result.Failure<Address>("City is required.");
        if (string.IsNullOrWhiteSpace(street))
            return Result.Failure<Address>("Street is required.");
        if (string.IsNullOrWhiteSpace(building))
            return Result.Failure<Address>("Building is required.");

        return Result.Success(new Address(
            city.Trim(),
            street.Trim(),
            building.Trim(),
            string.IsNullOrWhiteSpace(apartment) ? null : apartment.Trim(),
            longitude,
            latitude));
    }

    /// <inheritdoc/>
    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return City;
        yield return Street;
        yield return Building;
        yield return Apartment ?? string.Empty;
        yield return Longitude;
        yield return Latitude;
    }

    /// <inheritdoc/>
    public override string ToString()
    {
        var baseAddress = $"{City}, {Street}, {Building}";
        return Apartment is null ? baseAddress : $"{baseAddress}, кв. {Apartment}";
    }
}