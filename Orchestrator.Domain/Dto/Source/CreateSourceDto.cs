namespace Orchestrator.Domain.Dto.Source;

/// <summary>
/// DTO для создания нового источника.
/// </summary>
/// <param name="Name">Название источника.</param>
/// <param name="Path">Путь или URI источника.</param>
/// <param name="Description">Описание источника.</param>
public record CreateSourceDto(
	string Name,
	string Path,
	string? Description
);