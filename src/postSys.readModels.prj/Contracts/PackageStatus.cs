using HotChocolate;

namespace PostSys.ReadModels.Contracts;

/// <summary>Статусы жизненного цикла посылки.</summary>
public enum PackageStatus
{
    /// <summary>Посылка принята и находится на складе.</summary>
    [GraphQLName("OnWarehouse")]
    OnWarehouse,

    /// <summary>Посылка выдана почтальону и находится в доставке.</summary>
    [GraphQLName("InWork")]
    InWork,

    /// <summary>Посылка доставлена получателю.</summary>
    [GraphQLName("Delivered")]
    Delivered
}