namespace Elevate.api.Contracts.Requests;

public class LocationRequestContract
{
    public required string naam { get; set; }
    public required string adres { get; set; }
    public double? latitude { get; set; }
    public double? longitude { get; set; }
    public string? type { get; set; }
}
