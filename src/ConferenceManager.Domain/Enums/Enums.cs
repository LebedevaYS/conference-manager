namespace ConferenceManager.Domain.Enums;

/// <summary>Статус жизненного цикла конференции.</summary>
public enum ConferenceStatus
{
    Draft = 0,
    CallForPapers = 1,
    Review = 2,
    InProgress = 3,
    Completed = 4
}

/// <summary>Тип комитета конференции.</summary>
public enum CommitteeType
{
    Organizing = 0,
    Program = 1
}

/// <summary>Роль участника в комитете.</summary>
public enum MemberRole
{
    Chairman = 0,
    Secretary = 1,
    Member = 2
}

public static class EnumDisplay
{
    public static string ToRussian(this ConferenceStatus status) => status switch
    {
        ConferenceStatus.Draft => "Черновик",
        ConferenceStatus.CallForPapers => "Приём заявок",
        ConferenceStatus.Review => "Рецензирование",
        ConferenceStatus.InProgress => "Проведение",
        ConferenceStatus.Completed => "Завершена",
        _ => status.ToString()
    };

    public static string ToRussian(this CommitteeType type) => type switch
    {
        CommitteeType.Organizing => "Организационный",
        CommitteeType.Program => "Программный",
        _ => type.ToString()
    };

    public static string ToRussian(this MemberRole role) => role switch
    {
        MemberRole.Chairman => "Председатель",
        MemberRole.Secretary => "Секретарь",
        MemberRole.Member => "Член",
        _ => role.ToString()
    };
}
