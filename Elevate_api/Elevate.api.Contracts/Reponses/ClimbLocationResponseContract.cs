using Elevate.Domain.Model;

namespace Elevate.api.Contracts.Reponses;

public class ClimbLocationResponseContract
{
    public required int Id { get; set; } 
    public required string Name { get; set; }
    public required string Adres { get; set; }
    public required string Url { get; set; }
    public required ClimbVariant Type { get; set; }
}
