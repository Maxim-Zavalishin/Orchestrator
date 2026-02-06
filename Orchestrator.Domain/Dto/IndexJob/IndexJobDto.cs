namespace Orchestrator.Domain.Dto.IndexJob;

/// <summary>
/// DTO задачи индексации.
/// </summary>
/// <param name="Id">Id задачи.</param>
/// <param name="SourceId">Id источника.</param>
/// <param name="Status">Статус задачи.</param>
/// <param name="ErrorMessage">Сообщение об ошибке.</param>
/// <param name="CreatedAt">Дата создания.</param>
/// <param name="StartedAt">Дата начала выполнения.</param>
/// <param name="FinishedAt">Дата завершения.</param>
public record IndexJobDto(
	Guid Id,
	Guid SourceId,
	//IndexJobStatus Status,
	string? ErrorMessage,
	DateTime CreatedAt,
	DateTime? StartedAt,
	DateTime? FinishedAt
);