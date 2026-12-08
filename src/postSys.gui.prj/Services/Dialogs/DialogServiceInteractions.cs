using ReactiveUI;
using PostSys.Gui.Helpers;

namespace PostSys.Gui.Services.Dialogs;

/// <summary>Создаёт взаимодействия открытия для моделей представления.</summary>
public class DialogServiceInteractions
{
    /// <summary>Взаимодействие с вопросом перед действием в приложении.</summary>
    public Interaction<MessageContent, bool> ShowQuestionMessage { get; set; } = new();

    /// <summary>Взаимодействие с уведомлением об ошибке в приложении.</summary>
    public Interaction<MessageContent, bool> ShowErrorMessage { get; set; } = new();

    /// <summary>Взаимодействие с закрываемым окном в приложении.</summary>
    public Interaction<bool, bool> CloseWindow { get; set; } = new();
}