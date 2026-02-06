using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Orchestrator.Application.Interfaces;
using Orchestrator.DAL.Interfaces;
using Orchestrator.Domain.Dto.Source;
using Orchestrator.Domain.Entities;
using Orchestrator.Domain.Enum;
using Orchestrator.Domain.Result;
using Orchestrator.Domain.Resources;

namespace Orchestrator.Application.Services;

/// <summary>
/// Реализация сервиса управления источниками.
/// </summary>
public class SourceService : ISourceService
{
    private readonly IBaseRepository<Source> _sourceRepository;
    private readonly ILogger<SourceService> _logger;

    public SourceService(IBaseRepository<Source> sourceRepository, ILogger<SourceService> logger)
    {
        _sourceRepository = sourceRepository;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<CollectionResult<SourceDto>> GetAllSourcesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var sources = await _sourceRepository
              .GetAll()
              .Select(x => new SourceDto(
                          x.Id,
                          x.Name,
                          x.Path,
                          x.CreatedAt,
                          x.UpdatedAt
                      ))
              .ToListAsync(cancellationToken);

            if (!sources.Any())
            {
                return CollectionResult<SourceDto>.Failure(
                    ErrorMessage.SourceNotFound,
                    (int)ErrorCode.InternalServerError);
            }
            
            return new CollectionResult<SourceDto>
            {
                Data = sources
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при получении списка источников.");

            return BaseResult<SourceDto>.Failure(
                ErrorMessage.InternalServerError,
                (int)ErrorCode.InternalServerError,
                ex.ToString()
            ) as CollectionResult<Source>;
        }
    }
}
