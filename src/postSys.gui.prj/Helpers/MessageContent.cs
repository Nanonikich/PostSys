namespace PostSys.Gui.Helpers;

/// <summary>Текст сообщения.</summary>
public record MessageContent
{
    /// <summary>Заголовок сообщения.</summary>
    public string Title { get; init; }

    /// <summary>Контент сообщения.</summary>
    public string Message { get; init; }
}