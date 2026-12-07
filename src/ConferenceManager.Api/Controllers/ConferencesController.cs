using ConferenceManager.Api.Contracts;
using ConferenceManager.Domain.Abstractions;
using ConferenceManager.Domain.Entities;
using ConferenceManager.Domain.Enums;
using ConferenceManager.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace ConferenceManager.Api.Controllers;

/// <summary>CRUD-операции над конференциями и управление их жизненным циклом.</summary>
[ApiController]
[Route("api/conferences")]
[Produces("application/json")]
public class ConferencesController : ControllerBase
{
    private readonly IConferenceRepository _conferences;
    private readonly IRepository<Venue> _venues;
    private readonly IUnitOfWork _unitOfWork;

    public ConferencesController(IConferenceRepository conferences, IRepository<Venue> venues,
        IUnitOfWork unitOfWork)
    {
        _conferences = conferences;
        _venues = venues;
        _unitOfWork = unitOfWork;
    }

    /// <summary>Поиск конференций по статусу, году, городу и текстовому запросу.</summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ConferenceListItemDto>>> Search(
        [FromQuery] ConferenceStatus? status, [FromQuery] int? year, [FromQuery] string? city,
        [FromQuery] string? q, CancellationToken ct)
    {
        var items = await _conferences.SearchAsync(status, year, city, q, ct);
        return Ok(items.Select(c => c.ToListItem()));
    }

    /// <summary>Карточка конференции с площадкой, комитетами, составом и ключевыми датами.</summary>
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ConferenceDetailsDto>> GetById(Guid id, CancellationToken ct)
    {
        var conference = await _conferences.GetWithDetailsAsync(id, ct);
        if (conference is null)
            return NotFound(new { error = "Конференция не найдена." });

        return Ok(conference.ToDetails());
    }

    /// <summary>Допустимые переходы жизненного цикла для текущего статуса.</summary>
    [HttpGet("{id:guid}/transitions")]
    public async Task<ActionResult<IEnumerable<ConferenceStatus>>> GetTransitions(Guid id,
        CancellationToken ct)
    {
        var conference = await _conferences.GetByIdAsync(id, ct);
        if (conference is null)
            return NotFound(new { error = "Конференция не найдена." });

        return Ok(Domain.Services.ConferenceLifecycle.AllowedTargets(conference.Status));
    }

    /// <summary>Создание конференции.</summary>
    [HttpPost]
    public async Task<ActionResult<ConferenceDetailsDto>> Create([FromBody] ConferenceRequest request,
        CancellationToken ct)
    {
        var venue = await _venues.GetByIdAsync(request.VenueId, ct)
                    ?? throw new DomainException("Указанная площадка не найдена.");

        if (await _conferences.AbbreviationExistsAsync(request.Abbreviation, request.StartDate.Year, null, ct))
            throw new DomainException($"Конференция с аббревиатурой «{request.Abbreviation}» " +
                                      $"в {request.StartDate.Year} году уже существует.");

        var conference = new Conference();
        conference.Update(request.Name, request.Abbreviation, request.StartDate, request.EndDate,
            request.Website, venue.Id);

        await _conferences.AddAsync(conference, ct);
        await _unitOfWork.SaveChangesAsync(ct);

        var created = await _conferences.GetWithDetailsAsync(conference.Id, ct);
        return CreatedAtAction(nameof(GetById), new { id = conference.Id }, created!.ToDetails());
    }

    /// <summary>Изменение общих сведений о конференции.</summary>
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ConferenceDetailsDto>> Update(Guid id, [FromBody] ConferenceRequest request,
        CancellationToken ct)
    {
        var conference = await _conferences.GetWithDetailsAsync(id, ct);
        if (conference is null)
            return NotFound(new { error = "Конференция не найдена." });

        var venue = await _venues.GetByIdAsync(request.VenueId, ct)
                    ?? throw new DomainException("Указанная площадка не найдена.");

        if (await _conferences.AbbreviationExistsAsync(request.Abbreviation, request.StartDate.Year, id, ct))
            throw new DomainException($"Конференция с аббревиатурой «{request.Abbreviation}» " +
                                      $"в {request.StartDate.Year} году уже существует.");

        conference.Update(request.Name, request.Abbreviation, request.StartDate, request.EndDate,
            request.Website, venue.Id);
        await _unitOfWork.SaveChangesAsync(ct);

        return Ok(conference.ToDetails());
    }

    /// <summary>Удаление конференции вместе с комитетами и ключевыми датами.</summary>
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var conference = await _conferences.GetByIdAsync(id, ct);
        if (conference is null)
            return NotFound(new { error = "Конференция не найдена." });

        _conferences.Remove(conference);
        await _unitOfWork.SaveChangesAsync(ct);
        return NoContent();
    }

    /// <summary>Переход на следующий этап жизненного цикла.</summary>
    [HttpPost("{id:guid}/status")]
    public async Task<ActionResult<ConferenceDetailsDto>> ChangeStatus(Guid id,
        [FromBody] StatusChangeRequest request, CancellationToken ct)
    {
        var conference = await _conferences.GetWithDetailsAsync(id, ct);
        if (conference is null)
            return NotFound(new { error = "Конференция не найдена." });

        conference.ChangeStatus(request.Status);
        await _unitOfWork.SaveChangesAsync(ct);

        return Ok(conference.ToDetails());
    }
}
