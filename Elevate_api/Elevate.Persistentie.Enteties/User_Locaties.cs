using System;

namespace Elevate.Persistentie.Entities;

public class UserLocation
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int ClimbLocationId { get; set; }
    public bool Main { get; set; }
    public DateTime? LastVisited { get; set; }
    public int GradeId { get; set; }

    public User User { get; set; } = null!;
    public ClimbLocation ClimbLocation { get; set; } = null!;
    public Grade Grade { get; set; } = null!;
}

