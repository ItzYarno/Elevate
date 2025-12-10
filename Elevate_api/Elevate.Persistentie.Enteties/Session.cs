using System;

namespace Elevate.Persistentie.Entities;

public class Session
{
    public int Id { get; set; }

    public DateTime? StartSession { get; set; }
    public DateTime? EndSession { get; set; }
    public DateTime? DateSession { get; set; }

    public int User_Id { get; set; }
    public int Location_Id { get; set; }

    public User User { get; set; } = null!;
    public Locatie Locatie { get; set; } = null!;

    public ICollection<Attempt> Attempts { get; set; } = new List<Attempt>();
}


