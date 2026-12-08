namespace PostSys.ReadModels.Helpers;

/// <summary>Адрес доставки.</summary>
public class Address
{
    /// <summary>Город.</summary>
    public string City { get; init; } = null!;

    /// <summary>Улица.</summary>
    public string Street { get; init; } = null!;

    /// <summary>Дом.</summary>
    public string Building { get; init; } = null!;

    /// <summary>Квартира.</summary>
    public string? Apartment { get; init; }

    /// <summary>Долгота.</summary>
    public int Longitude { get; init; }

    /// <summary>Широта.</summary>
    public int Latitude { get; init; }
}