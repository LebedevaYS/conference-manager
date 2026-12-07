using ConferenceManager.Domain.Entities;
using ConferenceManager.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ConferenceManager.Infrastructure.Persistence;

/// <summary>Начальные (демонстрационные) данные, применяемые миграцией.</summary>
public static class ModelBuilderExtensions
{
    private static readonly Guid VenueSpbutId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid VenueExpoforumId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private static readonly Guid VenueInnopolisId = Guid.Parse("33333333-3333-3333-3333-333333333333");

    private static readonly Guid ConfId1 = Guid.Parse("aaaaaaaa-0000-0000-0000-000000000001");
    private static readonly Guid ConfId2 = Guid.Parse("aaaaaaaa-0000-0000-0000-000000000002");
    private static readonly Guid ConfId3 = Guid.Parse("aaaaaaaa-0000-0000-0000-000000000003");

    public static void SeedReferenceData(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Venue>().HasData(
            new Venue
            {
                Id = VenueSpbutId, Name = "СПбГУТ им. проф. М.А. Бонч-Бруевича",
                City = "Санкт-Петербург", Address = "пр. Большевиков, д. 22", Capacity = 600
            },
            new Venue
            {
                Id = VenueExpoforumId, Name = "Конгресс-центр «Экспофорум»",
                City = "Санкт-Петербург", Address = "Петербургское шоссе, д. 64/1", Capacity = 3000
            },
            new Venue
            {
                Id = VenueInnopolisId, Name = "Университет Иннополис",
                City = "Иннополис", Address = "ул. Университетская, д. 1", Capacity = 900
            });

        modelBuilder.Entity<Conference>().HasData(
            new Conference
            {
                Id = ConfId1, Name = "Информационные системы и технологии в цифровой экономике",
                Abbreviation = "ИСТ-2026", Status = ConferenceStatus.CallForPapers,
                StartDate = new DateTime(2026, 4, 15), EndDate = new DateTime(2026, 4, 17),
                Website = "https://ist-conf.example.ru", VenueId = VenueSpbutId
            },
            new Conference
            {
                Id = ConfId2, Name = "Телекоммуникационные и информационные технологии",
                Abbreviation = "ТИТ-2025", Status = ConferenceStatus.InProgress,
                StartDate = new DateTime(2025, 11, 20), EndDate = new DateTime(2025, 11, 22),
                Website = "https://tit-conf.example.ru", VenueId = VenueExpoforumId
            },
            new Conference
            {
                Id = ConfId3, Name = "Искусственный интеллект в прикладных задачах",
                Abbreviation = "AI-2024", Status = ConferenceStatus.Completed,
                StartDate = new DateTime(2024, 9, 10), EndDate = new DateTime(2024, 9, 12),
                Website = null, VenueId = VenueInnopolisId
            });

        modelBuilder.Entity<Milestone>().HasData(
            new Milestone
            {
                Id = Guid.Parse("bbbbbbbb-0000-0000-0000-000000000001"), ConferenceId = ConfId1,
                Title = "Начало приёма заявок", Date = new DateTime(2025, 12, 1),
                Comment = "Регистрация открыта на сайте конференции"
            },
            new Milestone
            {
                Id = Guid.Parse("bbbbbbbb-0000-0000-0000-000000000002"), ConferenceId = ConfId1,
                Title = "Окончание приёма заявок", Date = new DateTime(2026, 2, 1)
            },
            new Milestone
            {
                Id = Guid.Parse("bbbbbbbb-0000-0000-0000-000000000003"), ConferenceId = ConfId2,
                Title = "Публикация программы", Date = new DateTime(2025, 11, 5)
            });

        modelBuilder.Entity<Committee>().HasData(
            new Committee
            {
                Id = Guid.Parse("cccccccc-0000-0000-0000-000000000001"), ConferenceId = ConfId1,
                Type = CommitteeType.Organizing, Description = "Подготовка и проведение мероприятия"
            },
            new Committee
            {
                Id = Guid.Parse("cccccccc-0000-0000-0000-000000000002"), ConferenceId = ConfId1,
                Type = CommitteeType.Program, Description = "Рецензирование докладов и формирование программы"
            },
            new Committee
            {
                Id = Guid.Parse("cccccccc-0000-0000-0000-000000000003"), ConferenceId = ConfId2,
                Type = CommitteeType.Organizing, Description = "Логистика и техническое обеспечение"
            });

        modelBuilder.Entity<CommitteeMember>().HasData(
            new CommitteeMember
            {
                Id = Guid.Parse("dddddddd-0000-0000-0000-000000000001"),
                CommitteeId = Guid.Parse("cccccccc-0000-0000-0000-000000000001"),
                FullName = "Лебедева Юлия Сергеевна", Organization = "СПбГУТ",
                Position = "Секретарь оргкомитета", Email = "lebedeva@example.ru",
                Role = MemberRole.Chairman
            },
            new CommitteeMember
            {
                Id = Guid.Parse("dddddddd-0000-0000-0000-000000000002"),
                CommitteeId = Guid.Parse("cccccccc-0000-0000-0000-000000000002"),
                FullName = "Эль Сабаяр Шевченко Нидал", Organization = "СПбГУТ",
                Position = "Старший преподаватель", Degree = "к.т.н.",
                AcademicTitle = "доцент", Email = "sabayar@example.ru", Role = MemberRole.Chairman
            },
            new CommitteeMember
            {
                Id = Guid.Parse("dddddddd-0000-0000-0000-000000000003"),
                CommitteeId = Guid.Parse("cccccccc-0000-0000-0000-000000000002"),
                FullName = "Иванов Пётр Андреевич", Organization = "СПбГУТ",
                Position = "Профессор", Degree = "д.т.н.", AcademicTitle = "профессор",
                Email = "ivanov@example.ru", Role = MemberRole.Member
            });
    }
}
