using ConferenceManager.Domain.Abstractions;
using ConferenceManager.Domain.Entities;
using ConferenceManager.Domain.Enums;
using ConferenceManager.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ConferenceManager.Infrastructure.Repositories;

/// <summary>Обобщённая реализация репозитория поверх EF Core.</summary>
public class Repository<TEntity> : IRepository<TEntity> where TEntity : class
{
    protected readonly ConferenceDbContext Context;
    protected readonly DbSet<TEntity> Set;

    public Repository(ConferenceDbContext context)
    {
        Context = context;
        Set = context.Set<TEntity>();
    }

    public async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default)
        => await Set.AsNoTracking().ToListAsync(ct);

    public async Task<TEntity?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await Set.FindAsync(new object?[] { id }, ct);

    public async Task AddAsync(TEntity entity, CancellationToken ct = default)
        => await Set.AddAsync(entity, ct);

    public void Update(TEntity entity) => Set.Update(entity);

    public void Remove(TEntity entity) => Set.Remove(entity);
}

/// <summary>Репозиторий конференций: выборки с фильтрами и загрузкой связей.</summary>
public class ConferenceRepository : Repository<Conference>, IConferenceRepository
{
    public ConferenceRepository(ConferenceDbContext context) : base(context) { }

    public async Task<IReadOnlyList<Conference>> SearchAsync(
        ConferenceStatus? status = null, int? year = null, string? city = null,
        string? query = null, CancellationToken ct = default)
    {
        var q = Set.AsNoTracking()
            .Include(c => c.Venue)
            .Include(c => c.Milestones)
            .Include(c => c.Committees).ThenInclude(cm => cm.Members)
            .AsQueryable();

        if (status.HasValue)
            q = q.Where(c => c.Status == status.Value);

        if (year.HasValue)
            q = q.Where(c => c.StartDate.Year == year.Value);

        if (!string.IsNullOrWhiteSpace(city))
        {
            var lower = city.Trim().ToLower();
            q = q.Where(c => c.Venue!.City.ToLower().Contains(lower));
        }

        if (!string.IsNullOrWhiteSpace(query))
        {
            var lower = query.Trim().ToLower();
            q = q.Where(c => c.Name.ToLower().Contains(lower)
                          || c.Abbreviation.ToLower().Contains(lower));
        }

        return await q.OrderByDescending(c => c.StartDate).ToListAsync(ct);
    }

    public async Task<Conference?> GetWithDetailsAsync(Guid id, CancellationToken ct = default)
        => await Set
            .Include(c => c.Venue)
            .Include(c => c.Milestones)
            .Include(c => c.Committees).ThenInclude(cm => cm.Members)
            .FirstOrDefaultAsync(c => c.Id == id, ct);

    public async Task<bool> AbbreviationExistsAsync(string abbreviation, int year, Guid? excludeId = null,
        CancellationToken ct = default)
    {
        var abbr = abbreviation.Trim().ToUpperInvariant();
        return await Set.AnyAsync(c => c.Abbreviation == abbr
                                       && c.StartDate.Year == year
                                       && (excludeId == null || c.Id != excludeId), ct);
    }
}

/// <summary>Репозиторий комитетов.</summary>
public class CommitteeRepository : Repository<Committee>, ICommitteeRepository
{
    public CommitteeRepository(ConferenceDbContext context) : base(context) { }

    public async Task<Committee?> GetWithMembersAsync(Guid id, CancellationToken ct = default)
        => await Set.Include(c => c.Members)
                    .Include(c => c.Conference)
                    .FirstOrDefaultAsync(c => c.Id == id, ct);

    public async Task<IReadOnlyList<Committee>> GetByConferenceAsync(Guid conferenceId,
        CancellationToken ct = default)
        => await Set.AsNoTracking()
                    .Include(c => c.Members)
                    .Where(c => c.ConferenceId == conferenceId)
                    .ToListAsync(ct);
}
