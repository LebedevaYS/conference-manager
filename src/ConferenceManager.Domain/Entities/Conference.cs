using ConferenceManager.Domain.Enums;
using ConferenceManager.Domain.Exceptions;

namespace ConferenceManager.Domain.Entities;

/// <summary>
/// Конференция — агрегатный корень предметной области.
/// </summary>
public class Conference
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Abbreviation { get; set; } = string.Empty;
    public ConferenceStatus Status { get; set; } = ConferenceStatus.Draft;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string? Website { get; set; }

    /// <summary>Внешний ключ площадки (1..1).</summary>
    public Guid VenueId { get; set; }

    /// <summary>Свойство навигации: площадка проведения (1..1).</summary>
    public Venue? Venue { get; set; }

    /// <summary>Свойство навигации: ключевые даты мероприятия (0..*).</summary>
    public ICollection<Milestone> Milestones { get; set; } = new List<Milestone>();

    /// <summary>Свойство навигации: комитеты конференции (1..*).</summary>
    public ICollection<Committee> Committees { get; set; } = new List<Committee>();

    public void Update(string name, string abbreviation, DateTime startDate, DateTime endDate,
                       string? website, Guid venueId)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Название конференции обязательно.");
        if (string.IsNullOrWhiteSpace(abbreviation))
            throw new DomainException("Аббревиатура конференции обязательна.");
        if (endDate < startDate)
            throw new DomainException("Дата окончания не может быть раньше даты начала.");

        Name = name.Trim();
        Abbreviation = abbreviation.Trim().ToUpperInvariant();
        StartDate = startDate;
        EndDate = endDate;
        Website = string.IsNullOrWhiteSpace(website) ? null : website.Trim();
        VenueId = venueId;
    }

    /// <summary>
    /// Переход на следующий этап жизненного цикла. Допустимые переходы
    /// задаются политикой <see cref="Services.ConferenceLifecycle"/>.
    /// </summary>
    public void ChangeStatus(ConferenceStatus target)
    {
        Services.ConferenceLifecycle.EnsureTransition(Status, target);
        Status = target;
    }
}
