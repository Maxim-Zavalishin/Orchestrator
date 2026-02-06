using Orchestrator.Domain.Dto.Source;
using Orchestrator.Domain.Entities;
using Orchestrator.Domain.Result;

namespace Orchestrator.Application.Interfaces;

/// <summary>
/// Сервис для управления источниками данных (Source).
/// Source описывает внешний источник файлов, которые должны индексироваться.
/// </summary>
public interface ISourceService
{
    /// <summary>
    /// Получение списка всех источников.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Коллекция источников.</returns>
    Task<CollectionResult<SourceDto>> GetAllSourcesAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Получение источника по идентификатору.
    /// </summary>
    /// <param name="id">Id источника.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Источник.</returns>
    Task<BaseResult<Source>> GetSourceByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Создание нового источника.
    /// </summary>
    /// <param name="source">Создаваемый источник.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Созданный источник.</returns>
    Task<BaseResult<Source>> CreateSourceAsync(Source source, CancellationToken cancellationToken = default);

    /// <summary>
    /// Обновление существующего источника.
    /// </summary>
    /// <param name="source">Источник с обновленными данными.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Обновленный источник.</returns>
    Task<BaseResult<Source>> UpdateSourceAsync(Source source, CancellationToken cancellationToken = default);

    /// <summary>
    /// Удаление источника по идентификатору.
    /// </summary>
    /// <param name="id">Id источника.</param>
    /// <param name="cancellationToken">Токен отмены операции.</param>
    /// <returns>Флаг успешного удаления.</returns>
    Task<BaseResult<bool>> DeleteSourceAsync(Guid id, CancellationToken cancellationToken = default);
}
