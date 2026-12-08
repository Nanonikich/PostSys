using CSharpFunctionalExtensions;

namespace PostSys.Domain.ValueObjects;

/// <summary>Объект значения.</summary>
public class Dimensions : ValueObject
{
    /// <summary>Длина посылки.</summary>
    public double Length { get; }

    /// <summary>Ширина посылки.</summary>
    public double Width { get; }

    /// <summary>Высота посылки.</summary>
    public double Height { get; }

    /// <summary>Вес посылки.</summary>
    public double Weight { get; }

    private Dimensions(double length, double width, double height, double weight)
    {
        Length = length;
        Width = width;
        Height = height;
        Weight = weight;
    }

    /// <summary>Задаёт габариты посылки.</summary>
    /// <param name="length">Длина посылки.</param>
    /// <param name="width">Ширина посылки.</param>
    /// <param name="height">Высота посылки.</param>
    /// <param name="weight">Вес посылки.</param>
    /// <returns>Заданные габариты посылки.</returns>
    public static Result<Dimensions> Create(double length, double width, double height, double weight)
        => length < 0 || width < 0 || height < 0 || weight < 0
            ? Result.Failure<Dimensions>("Dimensions cannot be negative.")
            : Result.Success(new Dimensions(length, width, height, weight));

    /// <inheritdoc/>
    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Length;
        yield return Width;
        yield return Height;
        yield return Weight;
    }
}