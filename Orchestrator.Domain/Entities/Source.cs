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
	/// Статус источника (NeverIndexed, Indexing, Indexed, Failed).
	/// </summary>
	public SourceStatus? Status { get; set; }

	/// <summary>
	/// Список задач индексации для источника.
	/// </summary>
	public ICollection<IndexJob>? Jobs { get; set; } = new List<IndexJob>();
	
	/// <summary>
	/// Пометка на удаление.
	/// </summary>
	public bool IsDMark { get; set; } = false;
}