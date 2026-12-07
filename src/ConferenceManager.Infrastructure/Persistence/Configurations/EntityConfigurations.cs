using ConferenceManager.Domain.Entities;
using ConferenceManager.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConferenceManager.Infrastructure.Persistence.Configurations;

public class VenueConfiguration : IEntityTypeConfiguration<Venue>
{
    public void Configure(EntityTypeBuilder<Venue> builder)
    {
        builder.ToTable("Venues");
        builder.HasKey(v => v.Id);
        builder.Property(v => v.Name).IsRequired().HasMaxLength(200);
        builder.Property(v => v.City).IsRequired().HasMaxLength(100);
        builder.Property(v => v.Address).HasMaxLength(300);
        builder.HasMany(v => v.Conferences)
               .WithOne(c => c.Venue!)
               .HasForeignKey(c => c.VenueId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}

public class ConferenceConfiguration : IEntityTypeConfiguration<Conference>
{
    public void Configure(EntityTypeBuilder<Conference> builder)
    {
        builder.ToTable("Conferences");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Name).IsRequired().HasMaxLength(200);
        builder.Property(c => c.Abbreviation).IsRequired().HasMaxLength(30);
        builder.Property(c => c.Status).HasConversion<string>().HasMaxLength(30);
        builder.Property(c => c.Website).HasMaxLength(300);
        builder.HasIndex(c => new { c.Abbreviation, c.StartDate }).IsUnique();
        builder.HasMany(c => c.Milestones)
               .WithOne(m => m.Conference!)
               .HasForeignKey(m => m.ConferenceId)
               .OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(c => c.Committees)
               .WithOne(cm => cm.Conference!)
               .HasForeignKey(cm => cm.ConferenceId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}

public class MilestoneConfiguration : IEntityTypeConfiguration<Milestone>
{
    public void Configure(EntityTypeBuilder<Milestone> builder)
    {
        builder.ToTable("Milestones");
        builder.HasKey(m => m.Id);
        builder.Property(m => m.Title).IsRequired().HasMaxLength(200);
        builder.Property(m => m.Comment).HasMaxLength(500);
    }
}

public class CommitteeConfiguration : IEntityTypeConfiguration<Committee>
{
    public void Configure(EntityTypeBuilder<Committee> builder)
    {
        builder.ToTable("Committees");
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Type).HasConversion<string>().HasMaxLength(30);
        builder.Property(c => c.Description).HasMaxLength(500);
        builder.HasMany(c => c.Members)
               .WithOne(m => m.Committee!)
               .HasForeignKey(m => m.CommitteeId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}

public class CommitteeMemberConfiguration : IEntityTypeConfiguration<CommitteeMember>
{
    public void Configure(EntityTypeBuilder<CommitteeMember> builder)
    {
        builder.ToTable("CommitteeMembers");
        builder.HasKey(m => m.Id);
        builder.Property(m => m.FullName).IsRequired().HasMaxLength(200);
        builder.Property(m => m.Organization).HasMaxLength(200);
        builder.Property(m => m.Position).HasMaxLength(150);
        builder.Property(m => m.Degree).HasMaxLength(100);
        builder.Property(m => m.AcademicTitle).HasMaxLength(100);
        builder.Property(m => m.Email).IsRequired().HasMaxLength(150);
        builder.Property(m => m.Role).HasConversion<string>().HasMaxLength(30);
    }
}
