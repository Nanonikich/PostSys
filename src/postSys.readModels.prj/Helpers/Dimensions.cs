namespace PostSys.ReadModels.Helpers;

/// <summary>Габариты посылки.</summary>
public class Dimensions
{
    /// <summary>Длина.</summary>
    public double Length { get; init; }

    /// <summary>Ширина.</summary>
    public double Width { get; init; }

    /// <summary>Высота.</summary>
    public double Height { get; init; }

    /// <summary>Вес.</summary>
    public double Weight { get; init; }
}