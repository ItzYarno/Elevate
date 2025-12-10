using System;

namespace Elevate.Persistentie.Entities;

public class UserLocatie
{
    public int Id { get; set; }
    public int User_Id { get; set; }
    public int Locatie_Id { get; set; }
    public bool Main { get; set; }
    public DateTime? LastVisited { get; set; }
    public int Niveau_Id { get; set; }

    public User User { get; set; } = null!;
    public Locatie Locatie { get; set; } = null!;
    public Niveau Niveau { get; set; } = null!;
}

