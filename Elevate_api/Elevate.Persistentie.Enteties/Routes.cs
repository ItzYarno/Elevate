using System;

namespace Elevate.Persistentie.Entities;

public class Routes
{
    public int Id { get; set; }
    public int GradeId { get; set; }
    public DateTime? CreatedDate { get; set; }
    public int LocationId { get; set; }
    public double PosX { get; set; }
    public double PosY { get; set; }

    public Grade Grade { get; set; } = null!;
    public Location Location { get; set; } = null!;
    
    public ICollection<Project> Projects { get; set; } = new List<Project>();
}

