using System;

namespace Elevate.Persistentie.Entities;

public class Routes
{
    public int Id { get; set; }
    public int Niveau_Id { get; set; }
    public DateTime? AangemaaktDate { get; set; }
    public int Location_Id { get; set; }
    public double PosX { get; set; }
    public double PosY { get; set; }

    public Niveau Niveau { get; set; } = null!;
    public Locatie Locatie { get; set; } = null!;
    
    public ICollection<Project> Projects { get; set; } = new List<Project>();
}

