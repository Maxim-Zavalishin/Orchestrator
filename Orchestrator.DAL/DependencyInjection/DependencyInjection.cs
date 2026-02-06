using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Orchestrator.DAL.Interfaces;
using Orchestrator.DAL.Repositories;
using Orchestrator.Domain.Entities;

namespace Orchestrator.DAL.DependencyInjection;

public static class DependencyInjection
{
    /// <summary>
    /// Подключение базы данных и регистрация репозиториев.
    /// </summary>
    /// <param name="services"></param>
    /// <param name="configuration"></param>
    public static void AddDataAccessLayer(this IServiceCollection? services, IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("MSSQL"))
        );

        services.InitRepositories();
    }

    /// <summary>
    /// Регистрация всех репозиториев DAL.
    /// </summary>
    /// <param name="services"></param>
    private  static void InitRepositories(this IServiceCollection services)
    {
        services.AddScoped<IBaseRepository<Source>, BaseRepository<Source>>();
        services.AddScoped<IBaseRepository<IndexJob>, BaseRepository<IndexJob>>();
    }
}