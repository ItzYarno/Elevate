using System;

namespace Elevate.Persistentie.Entities;

public class Session
{
    public int Id { get; set; }

    public DateTime? StartSession { get; set; }
    public DateTime? EndSession { get; set; }

    public required string UserId { get; set; }
    public int ClimbLocationId { get; set; }
    public bool IsActive { get; set; }

    public ClimbLocation ClimbLocation { get; set; } = null!;

    public ICollection<Attempt> Attempts { get; set; } = new List<Attempt>();
}


