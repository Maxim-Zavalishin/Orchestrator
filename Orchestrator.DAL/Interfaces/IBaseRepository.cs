using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Orchestrator.DAL.Interfaces;

/// <summary>
/// Общий репозиторий для CRUD операций.
/// </summary>
/// <typeparam name="TEntity">Тип сущности</typeparam>
public interface IBaseRepository<TEntity> where TEntity : class
{
    /// <summary>
    /// Получение всех записей в таблице.
    /// </summary>
    /// <returns>IQueryable для дальнейшей фильтрации.</returns>
    IQueryable<TEntity> GetAll();

    /// <summary>
    /// Получение сущности по Id.
    /// </summary>
    /// <param name="id">Идентификатор сущности</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Сущность или выброс исключения, если не найдена</returns>
    Task<TEntity> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Создание новой сущности.
    /// </summary>
    /// <param name="entity">Сущность для создания</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Созданная сущность</returns>
    Task<TEntity> CreateAsync(TEntity entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Обновление существующей сущности.
    /// </summary>
    /// <param name="entity">Сущность для обновления</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Обновленная сущность</returns>
    Task<TEntity> UpdateAsync(TEntity entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Удаление сущности.
    /// </summary>
    /// <param name="entity">Сущность для удаления</param>
    /// <param name="cancellationToken">Токен отмены</param>
    /// <returns>Удаленная сущность</returns>
    Task<TEntity> RemoveAsync(TEntity entity, CancellationToken cancellationToken = default);

    /// <summary>
    /// Явное сохранение изменений в базе данных.
    /// </summary>
    /// <param name="cancellationToken">Токен отмены</param>
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}