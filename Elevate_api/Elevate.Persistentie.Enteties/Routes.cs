using System;
using Elevate.Domain.Model;

namespace Elevate.Persistentie.Entities;

public class Routes
{
    public int Id { get; set; }
    public int GradeId { get; set; }
    public DateTime? CreateAt { get; set; }
    public int ClimbLocationId { get; set; }
    public AngelType AngelType { get; set; }
    public TechnicalStyle TechnicalStyle { get; set; }
    public MovementType MovementType { get; set; }
    public string Name { get; set; } = string.Empty;
    public double PosX { get; set; }
    public double PosY { get; set; }

    public Grade Grade { get; set; } = null!;
    public ClimbLocation ClimbLocation { get; set; } = null!;
    
    public ICollection<Project> Projects { get; set; } = new List<Project>();
}

