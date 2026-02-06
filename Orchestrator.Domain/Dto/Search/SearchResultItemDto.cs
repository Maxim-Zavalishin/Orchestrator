namespace Orchestrator.Domain.Dto.Search;

/// <summary>
/// DTO одного найденного документа.
/// </summary>
/// <param name="DocumentId">Id документа во внешнем сервисе.</param>
/// <param name="Title">Название документа.</param>
/// <param name="Snippet">Фрагмент текста.</param>
/// <param name="SourcePath">Путь до документа.</param>
public record SearchResultItemDto(
	string DocumentId,
	string Title,
	string Snippet,
	string SourcePath
);