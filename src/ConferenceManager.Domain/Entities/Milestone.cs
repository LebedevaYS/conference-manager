namespace ConferenceManager.Domain.Entities;

/// <summary>
/// Ключевая дата (контрольная точка жизненного цикла конференции).
/// </summary>
public class Milestone
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string? Comment { get; set; }

    /// <summary>Внешний ключ конференции (1..1).</summary>
    public Guid ConferenceId { get; set; }

    /// <summary>Свойство навигации: конференция (1..1).</summary>
    public Conference? Conference { get; set; }

    public void Update(string title, DateTime date, string? comment)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new Exceptions.DomainException("Название этапа обязательно.");

        Title = title.Trim();
        Date = date;
        Comment = string.IsNullOrWhiteSpace(comment) ? null : comment.Trim();
    }
}
