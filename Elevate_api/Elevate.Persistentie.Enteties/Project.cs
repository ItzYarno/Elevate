using System;

namespace Elevate.Persistentie.Entities;

public class Project
{
    public int Id { get; set; }
    public DateTime DateStarted { get; set; }
    public DateTime? DateFinished { get; set; }

    public int User_Id { get; set; }
    public int Route_Id { get; set; }

    public User User { get; set; } = null!;
    public Routes Route { get; set; } = null!;

    public ICollection<Attempt> Attempts { get; set; } = new List<Attempt>();
}

