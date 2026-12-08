using PostSys.Gui.Services.Dialogs;

namespace PostSys.Gui.ViewModels;

/// <summary>Модель представления текущего заказа.</summary>
public class CurrentOrderViewModel : ViewModelBase
{
    /// <summary>Взаимодействие с диалоговыми окнами.</summary>
    public DialogServiceInteractions DialogServiceInteractions { get; init; } = new();

    /// <summary>Очистка данных выбранного заказа.</summary>
    public void Clear() { }
}