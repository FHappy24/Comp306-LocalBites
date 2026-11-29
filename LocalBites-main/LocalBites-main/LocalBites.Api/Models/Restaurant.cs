namespace LocalBites.Api.Models;

public sealed class Restaurant : Resource
{
    public string Name { get; set; } = string.Empty;
    public string LocationId { get; set; } = string.Empty;
    public string? Phone { get; set; }
}
