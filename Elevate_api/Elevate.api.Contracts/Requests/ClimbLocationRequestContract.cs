using Elevate.Domain.Model;

namespace Elevate.api.Contracts.Requests;

public class ClimbLocationRequestContract
{
    public required string Name { get; set; }
    public required string Adres { get; set; }
    public required ClimbVariant Type { get; set; } 
}
