using ConferenceManager.Domain.Abstractions;
using ConferenceManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ConferenceManager.Infrastructure.Persistence;

/// <summary>
/// Контекст Entity Framework Core — реализация единицы работы (Unit of Work).
/// </summary>
public class ConferenceDbContext : DbContext, IUnitOfWork
{
    public ConferenceDbContext(DbContextOptions<ConferenceDbContext> options) : base(options) { }

    public DbSet<Venue> Venues => Set<Venue>();
    public DbSet<Conference> Conferences => Set<Conference>();
    public DbSet<Milestone> Milestones => Set<Milestone>();
    public DbSet<Committee> Committees => Set<Committee>();
    public DbSet<CommitteeMember> CommitteeMembers => Set<CommitteeMember>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ConferenceDbContext).Assembly);
        modelBuilder.SeedReferenceData();
        base.OnModelCreating(modelBuilder);
    }
}
