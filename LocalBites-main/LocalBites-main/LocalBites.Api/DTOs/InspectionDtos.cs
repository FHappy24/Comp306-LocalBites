using System.ComponentModel.DataAnnotations;

namespace LocalBites.Api.DTOs;

public sealed class InspectionDto
{
    public string Id { get; set; } = string.Empty;
    public string RestaurantId { get; set; } = string.Empty;
    public DateOnly InspectionDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? SourceId { get; set; }
    public string? SourceUrl { get; set; }
}

public sealed class CreateInspectionDto
{
    [Required, StringLength(80)]
    public string RestaurantId { get; set; } = string.Empty;
    [Required]
    public DateOnly? InspectionDate { get; set; }
    [Required, StringLength(80)]
    public string Status { get; set; } = string.Empty;
    [StringLength(150)]
    public string? SourceId { get; set; }
    [Url, StringLength(500)]
    public string? SourceUrl { get; set; }
}

public sealed class ReplaceInspectionDto
{
    [Required, StringLength(80)]
    public string RestaurantId { get; set; } = string.Empty;
    [Required]
    public DateOnly? InspectionDate { get; set; }
    [Required, StringLength(80)]
    public string Status { get; set; } = string.Empty;
    [StringLength(150)]
    public string? SourceId { get; set; }
    [Url, StringLength(500)]
    public string? SourceUrl { get; set; }
}

public sealed class PatchInspectionDto
{
    [StringLength(80)]
    public string? RestaurantId { get; set; }
    public DateOnly? InspectionDate { get; set; }
    [StringLength(80)]
    public string? Status { get; set; }
    [StringLength(150)]
    public string? SourceId { get; set; }
    [Url, StringLength(500)]
    public string? SourceUrl { get; set; }
}

