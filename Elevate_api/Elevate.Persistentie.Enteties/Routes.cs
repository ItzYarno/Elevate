using System;

namespace Elevate.Persistentie.Entities;

public class Routes
{
    public int Id { get; set; }
    public int GradeId { get; set; }
    public DateTime? CreateAt { get; set; }
    public int ClimbLocationId { get; set; }
    public string Name { get; set; } = string.Empty;
    public double PosX { get; set; }
    public double PosY { get; set; }

    public Grade Grade { get; set; } = null!;
    public ClimbLocation ClimbLocation { get; set; } = null!;
    
    public ICollection<Project> Projects { get; set; } = new List<Project>();
}

