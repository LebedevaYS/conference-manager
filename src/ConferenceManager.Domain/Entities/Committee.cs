using ConferenceManager.Domain.Enums;

namespace ConferenceManager.Domain.Entities;

/// <summary>
/// Комитет конференции (организационный или программный).
/// </summary>
public class Committee
{
    public Guid Id { get; set; }
    public CommitteeType Type { get; set; } = CommitteeType.Organizing;
    public string Description { get; set; } = string.Empty;

    /// <summary>Внешний ключ конференции (1..1).</summary>
    public Guid ConferenceId { get; set; }

    /// <summary>Свойство навигации: конференция (1..1).</summary>
    public Conference? Conference { get; set; }

    /// <summary>Свойство навигации: члены комитета (1..*).</summary>
    public ICollection<CommitteeMember> Members { get; set; } = new List<CommitteeMember>();

    /// <summary>Добавление члена комитета с проверкой единственности председателя.</summary>
    public void AddMember(CommitteeMember member)
    {
        if (member.Role == MemberRole.Chairman &&
            Members.Any(m => m.Role == MemberRole.Chairman && m.Id != member.Id))
        {
            throw new Exceptions.DomainException("В комитете может быть только один председатель.");
        }

        member.CommitteeId = Id;
        Members.Add(member);
    }

    /// <summary>Смена роли члена комитета с проверкой единственности председателя.</summary>
    public void ChangeMemberRole(Guid memberId, MemberRole role)
    {
        var member = Members.FirstOrDefault(m => m.Id == memberId)
                     ?? throw new Exceptions.DomainException("Член комитета не найден.");

        if (role == MemberRole.Chairman &&
            Members.Any(m => m.Role == MemberRole.Chairman && m.Id != memberId))
        {
            throw new Exceptions.DomainException("В комитете может быть только один председатель.");
        }

        member.Role = role;
    }
}
