using Orchestrator.Domain.Enum;

namespace Orchestrator.Domain.Entities;

/// <summary>
/// Источник файлов для индексации.
/// </summary>
public class Source : BaseEntity
{
	/// <summary>
	/// Название источника.
	/// </summary>
	public string Name { get; set; } = null!;

	/// <summary>
	/// Путь или URI источника.
	/// </summary>
	public string Path { get; set; } = null!;

	/// <summary>
	/// Последняя запущенная задача индексации.
	/// </summary>
	public IndexJob? LastJob { get; set; }

	/// <summary>
	/// Id последней задачи индексации.
	/// </summary>
	public Guid? LastJobId { get; set; }

	/// <summary>
	/// Статус источника (NeverIndexed, Indexed, Indexing, Failed).
	/// </summary>
	public SourceStatus Status { get; set; }

	/// <summary>
	/// Мягкое удаление.
	/// </summary>
	public bool IsDeleted { get; set; } = false;
}