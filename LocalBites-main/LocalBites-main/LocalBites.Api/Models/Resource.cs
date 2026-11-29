namespace LocalBites.Api.Models;

public abstract class Resource
{
    public string Id { get; set; } = string.Empty;
    public string? SourceId { get; set; }
    public string? SourceUrl { get; set; }
}
