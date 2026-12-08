namespace PostSys.Application.Contracts;

/// <summary>Данные полного имени.</summary>
/// <param name="Surname">Фамилия.</param>
/// <param name="Name">Имя.</param>
/// <param name="Patronymic">Отчество.</param>
public sealed record FullnameDto(string Surname, string Name, string? Patronymic);

/// <summary>Габариты посылки.</summary>
/// <param name="Length">Длина.</param>
/// <param name="Width">Ширина.</param>
/// <param name="Height">Высота.</param>
/// <param name="Weight">Вес.</param>
public sealed record DimensionsDto(double? Length, double? Width, double? Height, double Weight);

/// <summary>Адрес доставки.</summary>
/// <param name="City">Город.</param>
/// <param name="Street">Улица.</param>
/// <param name="Building">Дом.</param>
/// <param name="Apartment">Квартира (необязательно).</param>
/// <param name="Longitude">Долгота.</param>
/// <param name="Latitude">Широта.</param>
public sealed record AddressDto(
    string City,
    string Street,
    string Building,
    string? Apartment,
    int Longitude,
    int Latitude);