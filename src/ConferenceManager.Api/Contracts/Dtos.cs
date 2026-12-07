using ConferenceManager.Domain.Entities;
using ConferenceManager.Domain.Enums;

namespace ConferenceManager.Api.Contracts;

// ---------------------------------------------------------------- запросы
public record VenueRequest(string Name, string City, string Address, int Capacity);

public record ConferenceRequest(string Name, string Abbreviation, DateTime StartDate, DateTime EndDate,
    string? Website, Guid VenueId);

public record StatusChangeRequest(ConferenceStatus Status);

public record CommitteeRequest(CommitteeType Type, string Description, Guid? ConferenceId);

public record MemberRequest(string FullName, string Organization, string Position, string? Degree,
    string? AcademicTitle, string Email, MemberRole Role, Guid? CommitteeId);

public record MilestoneRequest(string Title, DateTime Date, string? Comment, Guid? ConferenceId);

// ---------------------------------------------------------------- ответы
public record VenueDto(Guid Id, string Name, string City, string Address, int Capacity, int ConferenceCount);

public record ConferenceListItemDto(Guid Id, string Name, string Abbreviation, ConferenceStatus Status,
    DateTime StartDate, DateTime EndDate, string? Website, Guid VenueId, string VenueName, string City,
    int MilestoneCount, int CommitteeCount, int MemberCount);

public record ConferenceDetailsDto(Guid Id, string Name, string Abbreviation, ConferenceStatus Status,
    DateTime StartDate, DateTime EndDate, string? Website, VenueDto Venue,
    IReadOnlyList<MilestoneDto> Milestones, IReadOnlyList<CommitteeDto> Committees,
    IReadOnlyList<ConferenceStatus> AllowedTransitions);

public record MilestoneDto(Guid Id, string Title, DateTime Date, string? Comment, Guid ConferenceId);

public record CommitteeDto(Guid Id, CommitteeType Type, string Description, Guid ConferenceId,
    IReadOnlyList<MemberDto> Members);

public record MemberDto(Guid Id, string FullName, string Organization, string Position, string? Degree,
    string? AcademicTitle, string Email, MemberRole Role, Guid CommitteeId);

// ---------------------------------------------------------------- преобразования
public static class Mapping
{
    public static VenueDto ToDto(this Venue venue, int conferenceCount = 0)
        => new(venue.Id, venue.Name, venue.City, venue.Address, venue.Capacity, conferenceCount);

    public static MilestoneDto ToDto(this Milestone milestone)
        => new(milestone.Id, milestone.Title, milestone.Date, milestone.Comment, milestone.ConferenceId);

    public static MemberDto ToDto(this CommitteeMember member)
        => new(member.Id, member.FullName, member.Organization, member.Position, member.Degree,
               member.AcademicTitle, member.Email, member.Role, member.CommitteeId);

    public static CommitteeDto ToDto(this Committee committee)
        => new(committee.Id, committee.Type, committee.Description, committee.ConferenceId,
               committee.Members.Select(m => m.ToDto()).ToList());

    public static ConferenceListItemDto ToListItem(this Conference conference)
        => new(conference.Id, conference.Name, conference.Abbreviation, conference.Status,
               conference.StartDate, conference.EndDate, conference.Website, conference.VenueId,
               conference.Venue?.Name ?? string.Empty, conference.Venue?.City ?? string.Empty,
               conference.Milestones?.Count ?? 0, conference.Committees?.Count ?? 0,
               conference.Committees?.Sum(c => c.Members.Count) ?? 0);

    public static ConferenceDetailsDto ToDetails(this Conference conference)
        => new(conference.Id, conference.Name, conference.Abbreviation, conference.Status,
               conference.StartDate, conference.EndDate, conference.Website,
               conference.Venue!.ToDto(),
               conference.Milestones.OrderBy(m => m.Date).Select(m => m.ToDto()).ToList(),
               conference.Committees.OrderBy(c => c.Type).Select(c => c.ToDto()).ToList(),
               Domain.Services.ConferenceLifecycle.AllowedTargets(conference.Status).ToList());
}
