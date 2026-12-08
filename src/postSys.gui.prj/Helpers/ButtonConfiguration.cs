using System.Windows.Input;
using ReactiveUI;
using PostSys.Gui.ViewModels;

namespace PostSys.Gui.Helpers;

/// <summary>Настройки для основных кнопок.</summary>
public sealed class ButtonConfiguration : ViewModelBase
{
    private string _title;
    private string _imageSource;
    private bool _isEnabled;

    /// <summary>Заголовок.</summary>
    public string Title
    {
        get => _title;
        set => this.RaiseAndSetIfChanged(ref _title, value);
    }

    /// <summary>Путь к изображению.</summary>
    public string ImageSource
    {
        get => _imageSource;
        set => this.RaiseAndSetIfChanged(ref _imageSource, value);
    }

    /// <summary>Состояние кнопки.</summary>
    public bool IsEnabled
    {
        get => _isEnabled;
        set => this.RaiseAndSetIfChanged(ref _isEnabled, value);
    }

    /// <summary>Команда нажатия кнопки.</summary>
    public ICommand ClickCommand { get; init; }
}