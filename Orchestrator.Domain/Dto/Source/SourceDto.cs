namespace Orchestrator.Domain.Dto.Source;

/// <summary>
/// DTO источника.
/// </summary>
/// <param name="Id">Id источника.</param>
/// <param name="Name">Название источника.</param>
/// <param name="Path">Путь или URI источника.</param>
/// <param name="CreatedAt">Дата создания.</param>
/// <param name="UpdatedAt">Дата последнего обновления.</param>
public record SourceDto(
	Guid Id,
	string Name,
	string Path,
	DateTime CreatedAt,
	DateTime? UpdatedAt
);