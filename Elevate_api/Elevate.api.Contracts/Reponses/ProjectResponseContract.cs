namespace Elevate.api.Contracts.Reponses;

public class ProjectResponseContract
{
    public required int Id { get; set; }
    public required DateTime DateStarted { get; set; }
    public DateTime? DateFinished { get; set; }
    public required string UserId { get; set; }
    public required int RouteId { get; set; }
    public required UserResponseContract User { get; set; }
    public required RouteResponseContract Route { get; set; }
}
