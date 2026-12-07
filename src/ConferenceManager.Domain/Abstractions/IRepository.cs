using ConferenceManager.Domain.Entities;
using ConferenceManager.Domain.Enums;

namespace ConferenceManager.Domain.Abstractions;

/// <summary>
/// Базовый репозиторий (паттерн «Репозиторий»): абстракция доступа к данным,
/// скрывающая детали ORM и конкретной СУБД от слоя приложения.
/// </summary>
public interface IRepository<TEntity> where TEntity : class
{
    Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default);
    Task<TEntity?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task AddAsync(TEntity entity, CancellationToken ct = default);
    void Update(TEntity entity);
    void Remove(TEntity entity);
}

/// <summary>Репозиторий конференций с выборками, специфичными для предметной области.</summary>
public interface IConferenceRepository : IRepository<Conference>
{
    Task<IReadOnlyList<Conference>> SearchAsync(
        ConferenceStatus? status = null, int? year = null, string? city = null,
        string? query = null, CancellationToken ct = default);

    Task<Conference?> GetWithDetailsAsync(Guid id, CancellationToken ct = default);

    Task<bool> AbbreviationExistsAsync(string abbreviation, int year, Guid? excludeId = null,
        CancellationToken ct = default);
}

/// <summary>Репозиторий комитетов с загрузкой состава.</summary>
public interface ICommitteeRepository : IRepository<Committee>
{
    Task<Committee?> GetWithMembersAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Committee>> GetByConferenceAsync(Guid conferenceId, CancellationToken ct = default);
}

/// <summary>Единица работы: единая точка сохранения изменений.</summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
