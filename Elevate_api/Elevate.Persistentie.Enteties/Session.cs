using System;

namespace Elevate.Persistentie.Entities;

public class Session
{
    public int Id { get; set; }

    public DateTime? StartSession { get; set; }
    public DateTime? EndSession { get; set; }

    public int UserId { get; set; }
    public int ClimbLocationId { get; set; }

    public User User { get; set; } = null!;
    public ClimbLocation ClimbLocation { get; set; } = null!;

    public ICollection<Attempt> Attempts { get; set; } = new List<Attempt>();
}


