using System.ComponentModel.DataAnnotations;

namespace LocalBites.Api.DTOs;

public sealed class RestaurantDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string LocationId { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? SourceId { get; set; }
    public string? SourceUrl { get; set; }
}

public sealed class CreateRestaurantDto
{
    [Required, StringLength(200, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;
    [Required, StringLength(80)]
    public string LocationId { get; set; } = string.Empty;
    [StringLength(40)]
    public string? Phone { get; set; }
    [StringLength(150)]
    public string? SourceId { get; set; }
    [Url, StringLength(500)]
    public string? SourceUrl { get; set; }
}

public sealed class ReplaceRestaurantDto
{
    [Required, StringLength(200, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;
    [Required, StringLength(80)]
    public string LocationId { get; set; } = string.Empty;
    [StringLength(40)]
    public string? Phone { get; set; }
    [StringLength(150)]
    public string? SourceId { get; set; }
    [Url, StringLength(500)]
    public string? SourceUrl { get; set; }
}

public sealed class PatchRestaurantDto
{
    [StringLength(200, MinimumLength = 1)]
    public string? Name { get; set; }
    [StringLength(80)]
    public string? LocationId { get; set; }
    [StringLength(40)]
    public string? Phone { get; set; }
    [StringLength(150)]
    public string? SourceId { get; set; }
    [Url, StringLength(500)]
    public string? SourceUrl { get; set; }
}

