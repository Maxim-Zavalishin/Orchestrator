namespace Orchestrator.Domain.Entities;

/// <summary>
/// Базовая сущность с Id и временными метками.
/// </summary>
public abstract class BaseEntity
{
	/// <summary>
	/// Уникальный идентификатор сущности.
	/// </summary>
	public Guid Id { get; set; }

	/// <summary>
	/// Дата и время создания сущности.
	/// </summary>
	public DateTime CreatedAtUtc { get; set; }

	/// <summary>
	/// Дата и время последнего обновления сущности.
	/// </summary>
	public DateTime? UpdatedAtUtc { get; set; }
}
