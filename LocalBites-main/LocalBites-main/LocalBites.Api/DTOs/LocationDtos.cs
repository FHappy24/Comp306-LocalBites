using System.ComponentModel.DataAnnotations;

namespace LocalBites.Api.DTOs;

public sealed class LocationDto
{
    public string Id { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Province { get; set; } = string.Empty;
    public string? PostalCode { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public string? SourceId { get; set; }
    public string? SourceUrl { get; set; }
}

public sealed class CreateLocationDto
{
    [Required, StringLength(300)]
    public string Address { get; set; } = string.Empty;
    [Required, StringLength(100)]
    public string City { get; set; } = string.Empty;
    [Required, StringLength(80)]
    public string Province { get; set; } = string.Empty;
    [StringLength(20)]
    public string? PostalCode { get; set; }
    [Range(-90.0, 90.0)]
    public double? Latitude { get; set; }
    [Range(-180.0, 180.0)]
    public double? Longitude { get; set; }
    [StringLength(150)]
    public string? SourceId { get; set; }
    [Url, StringLength(500)]
    public string? SourceUrl { get; set; }
}

public sealed class ReplaceLocationDto
{
    [Required, StringLength(300)]
    public string Address { get; set; } = string.Empty;
    [Required, StringLength(100)]
    public string City { get; set; } = string.Empty;
    [Required, StringLength(80)]
    public string Province { get; set; } = string.Empty;
    [StringLength(20)]
    public string? PostalCode { get; set; }
    [Range(-90.0, 90.0)]
    public double? Latitude { get; set; }
    [Range(-180.0, 180.0)]
    public double? Longitude { get; set; }
    [StringLength(150)]
    public string? SourceId { get; set; }
    [Url, StringLength(500)]
    public string? SourceUrl { get; set; }
}

public sealed class PatchLocationDto
{
    [StringLength(300)]
    public string? Address { get; set; }
    [StringLength(100)]
    public string? City { get; set; }
    [StringLength(80)]
    public string? Province { get; set; }
    [StringLength(20)]
    public string? PostalCode { get; set; }
    [Range(-90.0, 90.0)]
    public double? Latitude { get; set; }
    [Range(-180.0, 180.0)]
    public double? Longitude { get; set; }
    [StringLength(150)]
    public string? SourceId { get; set; }
    [Url, StringLength(500)]
    public string? SourceUrl { get; set; }
}

