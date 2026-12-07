using ConferenceManager.Domain.Enums;

namespace ConferenceManager.Domain.Entities;

/// <summary>
/// Член комитета — персональный состав организационного или программного комитета.
/// </summary>
public class CommitteeMember
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Organization { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public string? Degree { get; set; }
    public string? AcademicTitle { get; set; }
    public string Email { get; set; } = string.Empty;
    public MemberRole Role { get; set; } = MemberRole.Member;

    /// <summary>Внешний ключ комитета (1..1).</summary>
    public Guid CommitteeId { get; set; }

    /// <summary>Свойство навигации: комитет (1..1).</summary>
    public Committee? Committee { get; set; }

    public void Update(string fullName, string organization, string position, string? degree,
                       string? academicTitle, string email, MemberRole role)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new Exceptions.DomainException("ФИО члена комитета обязательно.");
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            throw new Exceptions.DomainException("Укажите корректный адрес электронной почты.");

        FullName = fullName.Trim();
        Organization = organization?.Trim() ?? string.Empty;
        Position = position?.Trim() ?? string.Empty;
        Degree = string.IsNullOrWhiteSpace(degree) ? null : degree.Trim();
        AcademicTitle = string.IsNullOrWhiteSpace(academicTitle) ? null : academicTitle.Trim();
        Email = email.Trim();
        Role = role;
    }
}
