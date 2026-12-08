namespace PostSys.Domain.Contracts;

/// <summary>Статусы жизненного цикла посылки.</summary>
public enum PackageStatus
{
    /// <summary>Посылка принята и находится на складе (ещё не в доставке).</summary>
    OnWarehouse,

    /// <summary>Посылка выдана почтальону и находится в доставке.</summary>
    InWork,

    /// <summary>Посылка доставлена получателю.</summary>
    Delivered
}