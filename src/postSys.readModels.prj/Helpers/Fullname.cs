namespace PostSys.ReadModels.Helpers;

/// <summary>Данные об имени.</summary>
public class Fullname
{
    /// <summary>Фамилия.</summary>
    public string Surname { get; init; } = null!;

    /// <summary>Имя.</summary>
    public string Name { get; init; } = null!;

    /// <summary>Отчество.</summary>
    public string? Patronymic { get; init; }
}