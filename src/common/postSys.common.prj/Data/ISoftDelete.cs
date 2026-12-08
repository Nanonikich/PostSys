namespace PostSys.Common.Data;

/// <summary>Представляет инструмент, для поддержания soft-удаления.</summary>
public interface ISoftDelete
{
    /// <summary>Значение, указывающее, удалена ли сущность.</summary>
    bool IsDeleted { get; }
}