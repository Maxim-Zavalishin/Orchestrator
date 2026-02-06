namespace Orchestrator.Domain.Dto.Search;

/// <summary>
/// DTO ответа поиска.
/// </summary>
/// <param name="Query">Исходная поисковая строка.</param>
/// <param name="Total">Общее количество найденных документов.</param>
/// <param name="Items">Результаты поиска.</param>
public record SearchResponseDto(
	string Query,
	int Total,
	List<SearchResultItemDto> Items
);