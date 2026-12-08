using Avalonia.Controls;

namespace PostSys.Gui.Services.IconProvider;

/// <summary>Иконка для окон.</summary>
public interface IApplicationIconProvider
{
    /// <summary>Иконка приложения.</summary>
    WindowIcon Icon { get; }
}