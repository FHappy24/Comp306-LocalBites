using AutoMapper;
using LocalBites.Api.DTOs;
using LocalBites.Api.Models;
using LocalBites.Api.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace LocalBites.Api.Controllers;

[ApiController]
[Route("api/v1/restaurants")]
public sealed class RestaurantsController(
    IRepository<Restaurant> repository, IMapper mapper, IRepository<Location> locations, IRepository<Inspection> inspections) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<RestaurantDto>>> GetAll(
        CancellationToken ct, [FromQuery] string? q = null, [FromQuery] string? locationId = null,
        [FromQuery, Range(1, 100000)] int page = 1, [FromQuery, Range(1, 100)] int pageSize = 100)
    {
        IEnumerable<Restaurant> items = await repository.GetAllAsync(ct);
        if (!string.IsNullOrWhiteSpace(q))
            items = items.Where(x => x.Name.Contains(q, StringComparison.OrdinalIgnoreCase) || (x.Phone?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false));
        if (!string.IsNullOrWhiteSpace(locationId)) items = items.Where(x => x.LocationId == locationId);
        var result = items.OrderBy(x => x.Name).ThenBy(x => x.Id).ToList();
        Response.Headers["X-Total-Count"] = result.Count.ToString();
        return Ok(mapper.Map<List<RestaurantDto>>(result.Skip((page - 1) * pageSize).Take(pageSize)));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<RestaurantDto>> GetById(string id, CancellationToken ct)
    {
        var item = await repository.GetAsync(id, ct);
        return item is null ? NotFound() : Ok(mapper.Map<RestaurantDto>(item));
    }

    [HttpPost]
    public async Task<ActionResult<RestaurantDto>> Create(CreateRestaurantDto dto, CancellationToken ct)
    {
        var item = mapper.Map<Restaurant>(dto);
        item.Id = Guid.NewGuid().ToString("N");
        var error = await ValidateAsync(item, ct);
        if (error is not null) return BadRequest(new ProblemDetails { Title = error });
        if (!await repository.CreateAsync(item, ct)) return Conflict();
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, mapper.Map<RestaurantDto>(item));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<RestaurantDto>> Replace(string id, ReplaceRestaurantDto dto, CancellationToken ct)
    {
        if (await repository.GetAsync(id, ct) is null) return NotFound();
        var item = mapper.Map<Restaurant>(dto);
        item.Id = id;
        var error = await ValidateAsync(item, ct);
        if (error is not null) return BadRequest(new ProblemDetails { Title = error });
        if (!await repository.ReplaceAsync(item, ct)) return NotFound();
        return Ok(mapper.Map<RestaurantDto>(item));
    }

    [HttpPatch("{id}")]
    public async Task<ActionResult<RestaurantDto>> Patch(string id, PatchRestaurantDto dto, CancellationToken ct)
    {
        var item = await repository.GetAsync(id, ct);
        if (item is null) return NotFound();
        if (dto.Name is not null) item.Name = dto.Name;
        if (dto.LocationId is not null) item.LocationId = dto.LocationId;
        if (dto.Phone is not null) item.Phone = dto.Phone;
        if (dto.SourceId is not null) item.SourceId = dto.SourceId;
        if (dto.SourceUrl is not null) item.SourceUrl = dto.SourceUrl;
        var error = await ValidateAsync(item, ct);
        if (error is not null) return BadRequest(new ProblemDetails { Title = error });
        if (!await repository.ReplaceAsync(item, ct)) return NotFound();
        return Ok(mapper.Map<RestaurantDto>(item));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id, CancellationToken ct)
    {
        if (await repository.GetAsync(id, ct) is null) return NotFound();
        if ((await inspections.GetAllAsync(ct)).Any(x => x.RestaurantId == id))
            return Conflict(new ProblemDetails { Title = "Delete the restaurant's inspections first." });
        return await repository.DeleteAsync(id, ct) ? NoContent() : NotFound();
    }

    private async Task<string?> ValidateAsync(Restaurant item, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(item.Name)) return "Restaurant name is required.";
        if (await locations.GetAsync(item.LocationId, ct) is null) return "LocationId does not identify an existing location.";
        return null;
    }
}
