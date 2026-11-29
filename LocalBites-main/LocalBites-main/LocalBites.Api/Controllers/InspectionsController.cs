using AutoMapper;
using LocalBites.Api.DTOs;
using LocalBites.Api.Models;
using LocalBites.Api.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace LocalBites.Api.Controllers;

[ApiController]
[Route("api/v1/inspections")]
public sealed class InspectionsController(
    IRepository<Inspection> repository, IMapper mapper, IRepository<Restaurant> restaurants) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<InspectionDto>>> GetAll(
        CancellationToken ct, [FromQuery] string? q = null, [FromQuery] string? restaurantId = null,
        [FromQuery, Range(1, 100000)] int page = 1, [FromQuery, Range(1, 100)] int pageSize = 100)
    {
        IEnumerable<Inspection> items = await repository.GetAllAsync(ct);
        if (!string.IsNullOrWhiteSpace(q))
            items = items.Where(x => x.Status.Contains(q, StringComparison.OrdinalIgnoreCase) || x.InspectionDate.ToString("yyyy-MM-dd").Contains(q, StringComparison.OrdinalIgnoreCase));
        if (!string.IsNullOrWhiteSpace(restaurantId)) items = items.Where(x => x.RestaurantId == restaurantId);
        var result = items.OrderByDescending(x => x.InspectionDate).ThenBy(x => x.Id).ToList();
        Response.Headers["X-Total-Count"] = result.Count.ToString();
        return Ok(mapper.Map<List<InspectionDto>>(result.Skip((page - 1) * pageSize).Take(pageSize)));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<InspectionDto>> GetById(string id, CancellationToken ct)
    {
        var item = await repository.GetAsync(id, ct);
        return item is null ? NotFound() : Ok(mapper.Map<InspectionDto>(item));
    }

    [HttpPost]
    public async Task<ActionResult<InspectionDto>> Create(CreateInspectionDto dto, CancellationToken ct)
    {
        var item = mapper.Map<Inspection>(dto);
        item.Id = Guid.NewGuid().ToString("N");
        var error = await ValidateAsync(item, ct);
        if (error is not null) return BadRequest(new ProblemDetails { Title = error });
        if (!await repository.CreateAsync(item, ct)) return Conflict();
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, mapper.Map<InspectionDto>(item));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<InspectionDto>> Replace(string id, ReplaceInspectionDto dto, CancellationToken ct)
    {
        if (await repository.GetAsync(id, ct) is null) return NotFound();
        var item = mapper.Map<Inspection>(dto);
        item.Id = id;
        var error = await ValidateAsync(item, ct);
        if (error is not null) return BadRequest(new ProblemDetails { Title = error });
        if (!await repository.ReplaceAsync(item, ct)) return NotFound();
        return Ok(mapper.Map<InspectionDto>(item));
    }

    [HttpPatch("{id}")]
    public async Task<ActionResult<InspectionDto>> Patch(string id, PatchInspectionDto dto, CancellationToken ct)
    {
        var item = await repository.GetAsync(id, ct);
        if (item is null) return NotFound();
        if (dto.RestaurantId is not null) item.RestaurantId = dto.RestaurantId;
        if (dto.InspectionDate is not null) item.InspectionDate = dto.InspectionDate.Value;
        if (dto.Status is not null) item.Status = dto.Status;
        if (dto.SourceId is not null) item.SourceId = dto.SourceId;
        if (dto.SourceUrl is not null) item.SourceUrl = dto.SourceUrl;
        var error = await ValidateAsync(item, ct);
        if (error is not null) return BadRequest(new ProblemDetails { Title = error });
        if (!await repository.ReplaceAsync(item, ct)) return NotFound();
        return Ok(mapper.Map<InspectionDto>(item));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id, CancellationToken ct)
    {
        if (await repository.GetAsync(id, ct) is null) return NotFound();
        return await repository.DeleteAsync(id, ct) ? NoContent() : NotFound();
    }

    private async Task<string?> ValidateAsync(Inspection item, CancellationToken ct)
    {
        if (await restaurants.GetAsync(item.RestaurantId, ct) is null) return "RestaurantId does not identify an existing restaurant.";
        if (item.InspectionDate == default || item.InspectionDate > DateOnly.FromDateTime(DateTime.UtcNow)) return "InspectionDate must be a real, non-future date.";
        if (string.IsNullOrWhiteSpace(item.Status)) return "Status is required.";
        return null;
    }
}
