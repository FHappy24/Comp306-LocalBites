namespace LocalBites.Api.Models;

public sealed class Inspection : Resource
{
    public string RestaurantId { get; set; } = string.Empty;
    public DateOnly InspectionDate { get; set; }
    public string Status { get; set; } = string.Empty;
}
