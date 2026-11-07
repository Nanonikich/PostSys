namespace PostSys.Dal.Contracts;

/// <summary>Представляет тип единицы работы.</summary>
public enum UnitOfWorkType
{
    /// <summary>Сессия.</summary>
    Session,

    /// <summary>Транзакция.</summary>
    Transaction
}