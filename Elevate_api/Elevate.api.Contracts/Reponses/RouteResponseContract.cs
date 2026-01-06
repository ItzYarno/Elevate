using Elevate.Domain.Model;

namespace Elevate.api.Contracts.Reponses;

public class RouteResponseContract
{
    public required int Id { get; set; }
    public required GradeResponseContract Grade { get; set; }
    public required ClimbLocationResponseContract ClimbLocation { get; set; }
    public required AngelType AngelType { get; set; }
    public required TechnicalStyle TechnicalStyle { get; set; }
    public required MovementType MovementType { get; set; }
    public required string Name { get; set; }
    public DateTime? CreateAt { get; set; }
    public required double PosX { get; set; }
    public required double PosY { get; set; }
}
