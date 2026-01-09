namespace Elevate.Domain.Model;

public class ClimbLocationModel
{
    public int? Id { get; set; }
    public string Name { get; set; }
    public string Adres { get; set; }
    public string? Url { get; set; }
    public ClimbVariant Type { get; set; }
}
