namespace Orchestrator.Domain.Dto.Search;

/// <summary>
/// DTO запроса поиска.
/// </summary>
/// <param name="Query">Поисковая строка.</param>
/// <param name="SourceId">Фильтр по источнику.</param>
/// <param name="Limit">Количество результатов.</param>
/// <param name="Offset">Смещение.</param>
public record SearchRequestDto(
	string Query,
	Guid? SourceId,
	int Limit = 20,
	int Offset = 0
);