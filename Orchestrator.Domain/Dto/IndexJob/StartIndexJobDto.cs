namespace Orchestrator.Domain.Dto.IndexJob;

/// <summary>
/// DTO запроса на запуск индексации источника.
/// </summary>
/// <param name="SourceId">Id источника.</param>
/// <param name="ForceReindex">Флаг полной переиндексации.</param>
/// <param name="IdempotencyKey">Идемпотентный ключ запроса.</param>
public record StartIndexJobDto(
	Guid SourceId,
	bool ForceReindex,
	string? IdempotencyKey
);
