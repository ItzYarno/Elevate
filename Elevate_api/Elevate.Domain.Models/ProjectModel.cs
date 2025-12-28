namespace Elevate.Domain.Model;

public class ProjectModel
{
    public int? Id { get; set; }
    public DateTime DateStarted { get; set; }
    public DateTime? DateFinished { get; set; }
    public string UserId { get; set; }
    public int RouteId { get; set; }
    public UserModel User { get; set; }
    public RouteModel Route { get; set; }
}
