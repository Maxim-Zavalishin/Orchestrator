namespace Orchestrator.Domain.Dto.Source;

/// <summary>
/// DTO для обновления существующего источника.
/// </summary>
/// <param name="Id">Id источника.</param>
/// <param name="Name">Название источника.</param>
/// <param name="Path">Путь или URI источника.</param>
/// <param name="Description">Описание источника.</param>
public record UpdateSourceDto(
	Guid Id,
	string Name,
	string Path,
	string? Description
);