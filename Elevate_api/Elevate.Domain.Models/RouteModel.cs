namespace Elevate.Domain.Model;

public class RouteModel
{
    public int? Id { get; set; }
    public GradeModel Grade { get; set; }
    public ClimbLocationModel ClimbLocation { get; set; }
    public AngelType AngelType { get; set; }
    public TechnicalStyle TechnicalStyle { get; set; }
    public MovementType MovementType { get; set; }
    public string Name { get; set; }
    public DateTime CreateAt { get; set; }
    public double PosX { get; set; }
    public double PosY { get; set; }
}
