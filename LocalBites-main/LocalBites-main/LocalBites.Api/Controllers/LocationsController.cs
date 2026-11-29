using AutoMapper;
using LocalBites.Api.DTOs;
using LocalBites.Api.Models;
using LocalBites.Api.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace LocalBites.Api.Controllers;

[ApiController]
[Route("api/v1/locations")]
public sealed class LocationsController(
    IRepository<Location> repository, IMapper mapper, IRepository<Restaurant> restaurants) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<LocationDto>>> GetAll(
        CancellationToken ct, [FromQuery] string? q = null, [FromQuery] string? city = null,
        [FromQuery, Range(1, 100000)] int page = 1, [FromQuery, Range(1, 100)] int pageSize = 100)
    {
        IEnumerable<Location> items = await repository.GetAllAsync(ct);
        if (!string.IsNullOrWhiteSpace(q))
            items = items.Where(x => x.Address.Contains(q, StringComparison.OrdinalIgnoreCase) || x.City.Contains(q, StringComparison.OrdinalIgnoreCase) || (x.PostalCode?.Contains(q, StringComparison.OrdinalIgnoreCase) ?? false));
        if (!string.IsNullOrWhiteSpace(city)) items = items.Where(x => x.City.Equals(city, StringComparison.OrdinalIgnoreCase));
        var result = items.OrderBy(x => x.Address).ThenBy(x => x.Id).ToList();
        Response.Headers["X-Total-Count"] = result.Count.ToString();
        return Ok(mapper.Map<List<LocationDto>>(result.Skip((page - 1) * pageSize).Take(pageSize)));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<LocationDto>> GetById(string id, CancellationToken ct)
    {
        var item = await repository.GetAsync(id, ct);
        return item is null ? NotFound() : Ok(mapper.Map<LocationDto>(item));
    }

    [HttpPost]
    public async Task<ActionResult<LocationDto>> Create(CreateLocationDto dto, CancellationToken ct)
    {
        var item = mapper.Map<Location>(dto);
        item.Id = Guid.NewGuid().ToString("N");
        var error = await ValidateAsync(item, ct);
        if (error is not null) return BadRequest(new ProblemDetails { Title = error });
        if (!await repository.CreateAsync(item, ct)) return Conflict();
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, mapper.Map<LocationDto>(item));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<LocationDto>> Replace(string id, ReplaceLocationDto dto, CancellationToken ct)
    {
        if (await repository.GetAsync(id, ct) is null) return NotFound();
        var item = mapper.Map<Location>(dto);
        item.Id = id;
        var error = await ValidateAsync(item, ct);
        if (error is not null) return BadRequest(new ProblemDetails { Title = error });
        if (!await repository.ReplaceAsync(item, ct)) return NotFound();
        return Ok(mapper.Map<LocationDto>(item));
    }

    [HttpPatch("{id}")]
    public async Task<ActionResult<LocationDto>> Patch(string id, PatchLocationDto dto, CancellationToken ct)
    {
        var item = await repository.GetAsync(id, ct);
        if (item is null) return NotFound();
        if (dto.Address is not null) item.Address = dto.Address;
        if (dto.City is not null) item.City = dto.City;
        if (dto.Province is not null) item.Province = dto.Province;
        if (dto.PostalCode is not null) item.PostalCode = dto.PostalCode;
        if (dto.Latitude is not null) item.Latitude = dto.Latitude;
        if (dto.Longitude is not null) item.Longitude = dto.Longitude;
        if (dto.SourceId is not null) item.SourceId = dto.SourceId;
        if (dto.SourceUrl is not null) item.SourceUrl = dto.SourceUrl;
        var error = await ValidateAsync(item, ct);
        if (error is not null) return BadRequest(new ProblemDetails { Title = error });
        if (!await repository.ReplaceAsync(item, ct)) return NotFound();
        return Ok(mapper.Map<LocationDto>(item));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id, CancellationToken ct)
    {
        if (await repository.GetAsync(id, ct) is null) return NotFound();
        if ((await restaurants.GetAllAsync(ct)).Any(x => x.LocationId == id))
            return Conflict(new ProblemDetails { Title = "This location is referenced by a restaurant." });
        return await repository.DeleteAsync(id, ct) ? NoContent() : NotFound();
    }

    private Task<string?> ValidateAsync(Location item, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(item.Address) || string.IsNullOrWhiteSpace(item.City) ||
            string.IsNullOrWhiteSpace(item.Province)) return Task.FromResult<string?>("Address, city and province are required.");
        if (item.Latitude.HasValue != item.Longitude.HasValue) return Task.FromResult<string?>("Provide both coordinates or neither.");
        return Task.FromResult<string?>(null);
    }
}
