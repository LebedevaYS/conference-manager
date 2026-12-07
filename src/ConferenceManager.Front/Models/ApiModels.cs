namespace ConferenceManager.Front.Models;

/// <summary>Модели, соответствующие DTO API-службы (перечисления приходят строками).</summary>
public record VenueDto(Guid Id, string Name, string City, string Address, int Capacity, int ConferenceCount);

public record ConferenceListItem(Guid Id, string Name, string Abbreviation, string Status,
    DateTime StartDate, DateTime EndDate, string? Website, Guid VenueId, string VenueName, string City,
    int MilestoneCount, int CommitteeCount, int MemberCount);

public record ConferenceDetails(Guid Id, string Name, string Abbreviation, string Status,
    DateTime StartDate, DateTime EndDate, string? Website, VenueDto Venue,
    List<MilestoneDto> Milestones, List<CommitteeDto> Committees, List<string> AllowedTransitions);

public record CommitteeDto(Guid Id, string Type, string Description, Guid ConferenceId,
    List<MemberDto> Members);

public record MemberDto(Guid Id, string FullName, string Organization, string Position, string? Degree,
    string? AcademicTitle, string Email, string Role, Guid CommitteeId);

public record MilestoneDto(Guid Id, string Title, DateTime Date, string? Comment, Guid ConferenceId);

// ---------------------------------------------------------------- формы
public class ConferenceForm
{
    public string Name { get; set; } = string.Empty;
    public string Abbreviation { get; set; } = string.Empty;
    public DateTime StartDate { get; set; } = DateTime.Today;
    public DateTime EndDate { get; set; } = DateTime.Today.AddDays(2);
    public string? Website { get; set; }
    public Guid VenueId { get; set; }
}

public class VenueForm
{
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public int Capacity { get; set; }
}

public class CommitteeForm
{
    public string Type { get; set; } = "Organizing";
    public string Description { get; set; } = string.Empty;
    public Guid? ConferenceId { get; set; }
}

public class MemberForm
{
    public string FullName { get; set; } = string.Empty;
    public string Organization { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public string? Degree { get; set; }
    public string? AcademicTitle { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = "Member";
    public Guid? CommitteeId { get; set; }
}

public class MilestoneForm
{
    public string Title { get; set; } = string.Empty;
    public DateTime Date { get; set; } = DateTime.Today;
    public string? Comment { get; set; }
    public Guid? ConferenceId { get; set; }
}

/// <summary>Русские подписи для кодов перечислений, приходящих из API.</summary>
public static class Labels
{
    private static readonly Dictionary<string, string> Statuses = new()
    {
        ["Draft"] = "Черновик",
        ["CallForPapers"] = "Приём заявок",
        ["Review"] = "Рецензирование",
        ["InProgress"] = "Проведение",
        ["Completed"] = "Завершена"
    };

    private static readonly Dictionary<string, string> CommitteeTypes = new()
    {
        ["Organizing"] = "Организационный",
        ["Program"] = "Программный"
    };

    private static readonly Dictionary<string, string> Roles = new()
    {
        ["Chairman"] = "Председатель",
        ["Secretary"] = "Секретарь",
        ["Member"] = "Член"
    };

    public static string Status(string code) => Statuses.TryGetValue(code, out var v) ? v : code;
    public static string CommitteeType(string code) => CommitteeTypes.TryGetValue(code, out var v) ? v : code;
    public static string Role(string code) => Roles.TryGetValue(code, out var v) ? v : code;

    public static string StatusBadge(string code) => code switch
    {
        "Draft" => "bg-secondary",
        "CallForPapers" => "bg-info text-dark",
        "Review" => "bg-warning text-dark",
        "InProgress" => "bg-primary",
        "Completed" => "bg-success",
        _ => "bg-secondary"
    };

    public static IEnumerable<KeyValuePair<string, string>> AllStatuses => Statuses;
    public static IEnumerable<KeyValuePair<string, string>> AllRoles => Roles;
    public static IEnumerable<KeyValuePair<string, string>> AllCommitteeTypes => CommitteeTypes;
}
