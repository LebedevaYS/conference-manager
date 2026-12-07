using ConferenceManager.Api.Contracts;
using ConferenceManager.Domain.Abstractions;
using ConferenceManager.Domain.Entities;
using ConferenceManager.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace ConferenceManager.Api.Controllers;

/// <summary>CRUD-операции над комитетами конференции.</summary>
[ApiController]
[Route("api/committees")]
[Produces("application/json")]
public class CommitteesController : ControllerBase
{
    private readonly ICommitteeRepository _committees;
    private readonly IConferenceRepository _conferences;
    private readonly IUnitOfWork _unitOfWork;

    public CommitteesController(ICommitteeRepository committees, IConferenceRepository conferences,
        IUnitOfWork unitOfWork)
    {
        _committees = committees;
        _conferences = conferences;
        _unitOfWork = unitOfWork;
    }

    /// <summary>Комитеты конференции с составом.</summary>
    [HttpGet("/api/conferences/{conferenceId:guid}/committees")]
    public async Task<ActionResult<IEnumerable<CommitteeDto>>> GetByConference(Guid conferenceId,
        CancellationToken ct)
    {
        var committees = await _committees.GetByConferenceAsync(conferenceId, ct);
        return Ok(committees.OrderBy(c => c.Type).Select(c => c.ToDto()));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CommitteeDto>> GetById(Guid id, CancellationToken ct)
    {
        var committee = await _committees.GetWithMembersAsync(id, ct);
        if (committee is null)
            return NotFound(new { error = "Комитет не найден." });

        return Ok(committee.ToDto());
    }

    [HttpPost]
    public async Task<ActionResult<CommitteeDto>> Create([FromBody] CommitteeRequest request,
        CancellationToken ct)
    {
        if (request.ConferenceId is null || request.ConferenceId == Guid.Empty)
            throw new DomainException("Не указана конференция для комитета.");

        _ = await _conferences.GetByIdAsync(request.ConferenceId.Value, ct)
            ?? throw new DomainException("Конференция не найдена.");

        var existing = await _committees.GetByConferenceAsync(request.ConferenceId.Value, ct);
        if (existing.Any(c => c.Type == request.Type))
            throw new DomainException("У конференции уже есть комитет такого типа.");

        var committee = new Committee
        {
            ConferenceId = request.ConferenceId.Value,
            Type = request.Type,
            Description = request.Description?.Trim() ?? string.Empty
        };

        await _committees.AddAsync(committee, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(GetById), new { id = committee.Id }, committee.ToDto());
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<CommitteeDto>> Update(Guid id, [FromBody] CommitteeRequest request,
        CancellationToken ct)
    {
        var committee = await _committees.GetWithMembersAsync(id, ct);
        if (committee is null)
            return NotFound(new { error = "Комитет не найден." });

        committee.Type = request.Type;
        committee.Description = request.Description?.Trim() ?? string.Empty;
        await _unitOfWork.SaveChangesAsync(ct);

        return Ok(committee.ToDto());
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var committee = await _committees.GetByIdAsync(id, ct);
        if (committee is null)
            return NotFound(new { error = "Комитет не найден." });

        _committees.Remove(committee);
        await _unitOfWork.SaveChangesAsync(ct);
        return NoContent();
    }
}
