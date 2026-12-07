using ConferenceManager.Api.Contracts;
using ConferenceManager.Domain.Abstractions;
using ConferenceManager.Domain.Entities;
using ConferenceManager.Domain.Enums;
using ConferenceManager.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace ConferenceManager.Api.Controllers;

/// <summary>CRUD-операции над персональным составом комитетов.</summary>
[ApiController]
[Route("api/members")]
[Produces("application/json")]
public class MembersController : ControllerBase
{
    private readonly ICommitteeRepository _committees;
    private readonly IUnitOfWork _unitOfWork;

    public MembersController(ICommitteeRepository committees, IUnitOfWork unitOfWork)
    {
        _committees = committees;
        _unitOfWork = unitOfWork;
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<MemberDto>> GetById(Guid id, CancellationToken ct)
    {
        var committee = await FindCommitteeByMemberAsync(id, ct);
        var member = committee?.Members.FirstOrDefault(m => m.Id == id);

        return member is null
            ? NotFound(new { error = "Член комитета не найден." })
            : Ok(member.ToDto());
    }

    /// <summary>Добавление члена комитета.</summary>
    [HttpPost]
    public async Task<ActionResult<MemberDto>> Create([FromBody] MemberRequest request, CancellationToken ct)
    {
        if (request.CommitteeId is null || request.CommitteeId == Guid.Empty)
            throw new DomainException("Не указан комитет.");

        var committee = await _committees.GetWithMembersAsync(request.CommitteeId.Value, ct)
                         ?? throw new DomainException("Комитет не найден.");

        var member = new CommitteeMember();
        member.Update(request.FullName, request.Organization, request.Position, request.Degree,
            request.AcademicTitle, request.Email, request.Role);

        committee.AddMember(member);
        await _unitOfWork.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(GetById), new { id = member.Id }, member.ToDto());
    }

    /// <summary>Изменение сведений о члене комитета.</summary>
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<MemberDto>> Update(Guid id, [FromBody] MemberRequest request,
        CancellationToken ct)
    {
        var committee = await FindCommitteeByMemberAsync(id, ct)
                        ?? throw new DomainException("Комитет члена не найден.");

        var member = committee.Members.FirstOrDefault(m => m.Id == id)
                     ?? throw new DomainException("Член комитета не найден.");

        if (request.Role == MemberRole.Chairman &&
            committee.Members.Any(m => m.Role == MemberRole.Chairman && m.Id != id))
        {
            throw new DomainException("В комитете может быть только один председатель.");
        }

        member.Update(request.FullName, request.Organization, request.Position, request.Degree,
            request.AcademicTitle, request.Email, request.Role);

        await _unitOfWork.SaveChangesAsync(ct);

        return Ok(member.ToDto());
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var committee = await FindCommitteeByMemberAsync(id, ct)
                        ?? throw new DomainException("Комитет члена не найден.");

        var member = committee.Members.FirstOrDefault(m => m.Id == id)
                     ?? throw new DomainException("Член комитета не найден.");

        committee.Members.Remove(member);
        await _unitOfWork.SaveChangesAsync(ct);
        return NoContent();
    }

    private async Task<Committee?> FindCommitteeByMemberAsync(Guid memberId, CancellationToken ct)
    {
        var committees = await _committees.GetAllAsync(ct);
        foreach (var committee in committees)
        {
            var detailed = await _committees.GetWithMembersAsync(committee.Id, ct);
            if (detailed is not null && detailed.Members.Any(m => m.Id == memberId))
                return detailed;
        }

        return null;
    }
}
