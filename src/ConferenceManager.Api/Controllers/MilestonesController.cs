using ConferenceManager.Api.Contracts;
using ConferenceManager.Domain.Abstractions;
using ConferenceManager.Domain.Entities;
using ConferenceManager.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ConferenceManager.Api.Controllers;

/// <summary>CRUD-операции над ключевыми датами конференции.</summary>
[ApiController]
[Route("api/milestones")]
[Produces("application/json")]
public class MilestonesController : ControllerBase
{
    private readonly IRepository<Milestone> _milestones;
    private readonly IConferenceRepository _conferences;
    private readonly IUnitOfWork _unitOfWork;

    public MilestonesController(IRepository<Milestone> milestones, IConferenceRepository conferences,
        IUnitOfWork unitOfWork)
    {
        _milestones = milestones;
        _conferences = conferences;
        _unitOfWork = unitOfWork;
    }

    [HttpGet("/api/conferences/{conferenceId:guid}/milestones")]
    public async Task<ActionResult<IEnumerable<MilestoneDto>>> GetByConference(Guid conferenceId,
        CancellationToken ct)
    {
        var all = await _milestones.GetAllAsync(ct);
        return Ok(all.Where(m => m.ConferenceId == conferenceId)
                     .OrderBy(m => m.Date)
                     .Select(m => m.ToDto()));
    }

    [HttpPost]
    public async Task<ActionResult<MilestoneDto>> Create([FromBody] MilestoneRequest request,
        CancellationToken ct)
    {
        if (request.ConferenceId is null || request.ConferenceId == Guid.Empty)
            throw new DomainException("Не указана конференция для ключевой даты.");

        _ = await _conferences.GetByIdAsync(request.ConferenceId.Value, ct)
            ?? throw new DomainException("Конференция не найдена.");

        var milestone = new Milestone { ConferenceId = request.ConferenceId.Value };
        milestone.Update(request.Title, request.Date, request.Comment);

        await _milestones.AddAsync(milestone, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(GetByConference),
            new { conferenceId = milestone.ConferenceId }, milestone.ToDto());
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<MilestoneDto>> Update(Guid id, [FromBody] MilestoneRequest request,
        CancellationToken ct)
    {
        var milestone = await _milestones.GetByIdAsync(id, ct);
        if (milestone is null)
            return NotFound(new { error = "Ключевая дата не найдена." });

        milestone.Update(request.Title, request.Date, request.Comment);
        await _unitOfWork.SaveChangesAsync(ct);

        return Ok(milestone.ToDto());
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var milestone = await _milestones.GetByIdAsync(id, ct);
        if (milestone is null)
            return NotFound(new { error = "Ключевая дата не найдена." });

        _milestones.Remove(milestone);
        await _unitOfWork.SaveChangesAsync(ct);
        return NoContent();
    }
}
