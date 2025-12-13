using System;

namespace Elevate.Persistentie.Entities;

public class UserLocation
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int LocationId { get; set; }
    public bool Main { get; set; }
    public DateTime? LastVisited { get; set; }
    public int LevelId { get; set; }

    public User User { get; set; } = null!;
    public Location Location { get; set; } = null!;
    public Level Level { get; set; } = null!;
}

