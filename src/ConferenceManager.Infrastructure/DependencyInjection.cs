using ConferenceManager.Domain.Abstractions;
using ConferenceManager.Domain.Entities;
using ConferenceManager.Infrastructure.Persistence;
using ConferenceManager.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ConferenceManager.Infrastructure;

/// <summary>Регистрация инфраструктурного слоя в контейнере зависимостей.</summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Default")
                               ?? "Data Source=data/conferences.db";

        services.AddDbContext<ConferenceDbContext>(options => options.UseSqlite(connectionString));

        services.AddScoped<IConferenceRepository, ConferenceRepository>();
        services.AddScoped<ICommitteeRepository, CommitteeRepository>();
        services.AddScoped<IRepository<Venue>, Repository<Venue>>();
        services.AddScoped<IRepository<Milestone>, Repository<Milestone>>();
        services.AddScoped<IRepository<CommitteeMember>, Repository<CommitteeMember>>();
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<ConferenceDbContext>());

        return services;
    }
}
