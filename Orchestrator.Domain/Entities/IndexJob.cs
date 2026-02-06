using Orchestrator.Domain.Enum;

namespace Orchestrator.Domain.Entities;

/// <summary>
/// Задача индексации.
/// </summary>
public class IndexJob : BaseEntity
{
	/// <summary>
	/// Источник, для которого создается задача.
	/// </summary>
	public Source Source { get; set; } = null!;

	/// <summary>
	/// Id источника.
	/// </summary>
	public Guid SourceId { get; set; }

	/// <summary>
	/// Статус задачи (Queued, Running, Completed, Failed, Cancelled).
	/// </summary>
	public JobStatus Status { get; set; }

	/// <summary>
	/// Id задачи во внешнем сервисе поиска.
	/// </summary>
	public string? ExternalTaskId { get; set; }

	/// <summary>
	/// Сообщение об ошибке (если есть).
	/// </summary>
	public string? ErrorMessage { get; set; }

	/// <summary>
	/// Дата и время начала обработки задачи.
	/// </summary>
	public DateTime? StartedAtUtc { get; set; }

	/// <summary>
	/// Дата и время завершения задачи.
	/// </summary>
	public DateTime? FinishedAtUtc { get; set; }
}