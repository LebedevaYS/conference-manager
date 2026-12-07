using ConferenceManager.Api.Contracts;
using ConferenceManager.Domain.Abstractions;
using ConferenceManager.Domain.Entities;
using ConferenceManager.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace ConferenceManager.Api.Controllers;

/// <summary>CRUD-операции над площадками проведения.</summary>
[ApiController]
[Route("api/venues")]
[Produces("application/json")]
public class VenuesController : ControllerBase
{
    private readonly IRepository<Venue> _venues;
    private readonly IConferenceRepository _conferences;
    private readonly IUnitOfWork _unitOfWork;

    public VenuesController(IRepository<Venue> venues, IConferenceRepository conferences,
        IUnitOfWork unitOfWork)
    {
        _venues = venues;
        _conferences = conferences;
        _unitOfWork = unitOfWork;
    }

    /// <summary>Список площадок с количеством проводимых конференций.</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<VenueDto>>> GetAll(CancellationToken ct)
    {
        var venues = await _venues.GetAllAsync(ct);
        var conferences = await _conferences.GetAllAsync(ct);

        return Ok(venues.Select(v => v.ToDto(conferences.Count(c => c.VenueId == v.Id)))
                        .OrderBy(v => v.Name));
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<VenueDto>> GetById(Guid id, CancellationToken ct)
    {
        var venue = await _venues.GetByIdAsync(id, ct);
        if (venue is null)
            return NotFound(new { error = "Площадка не найдена." });

        var conferences = await _conferences.GetAllAsync(ct);
        return Ok(venue.ToDto(conferences.Count(c => c.VenueId == venue.Id)));
    }

    [HttpPost]
    public async Task<ActionResult<VenueDto>> Create([FromBody] VenueRequest request, CancellationToken ct)
    {
        var venue = new Venue();
        venue.Update(request.Name, request.City, request.Address, request.Capacity);

        await _venues.AddAsync(venue, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(GetById), new { id = venue.Id }, venue.ToDto());
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<VenueDto>> Update(Guid id, [FromBody] VenueRequest request,
        CancellationToken ct)
    {
        var venue = await _venues.GetByIdAsync(id, ct);
        if (venue is null)
            return NotFound(new { error = "Площадка не найдена." });

        venue.Update(request.Name, request.City, request.Address, request.Capacity);

        await _unitOfWork.SaveChangesAsync(ct);

        return Ok(venue.ToDto());
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var venue = await _venues.GetByIdAsync(id, ct);
        if (venue is null)
            return NotFound(new { error = "Площадка не найдена." });

        var conferences = await _conferences.GetAllAsync(ct);
        var used = conferences.Count(c => c.VenueId == id);
        if (used > 0)
            throw new DomainException($"Площадка используется в {used} конференц. " +
                                      "Сначала перенесите или удалите эти конференции.");

        _venues.Remove(venue);
        await _unitOfWork.SaveChangesAsync(ct);
        return NoContent();
    }
}
