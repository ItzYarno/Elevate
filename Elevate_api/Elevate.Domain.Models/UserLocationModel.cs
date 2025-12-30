using Elevate.Domain.Model;

namespace Elevate.Domain.Models;

public class UserLocationModel
{
    public int Id { get; set; }
    public string UserId { get; set; }
    public int ClimbLocationId { get; set; }
    public bool Main { get; set; }
    public DateTime? LastVisited { get; set; }
    public int GradeId { get; set; }
    public ClimbLocationModel ClimbLocation { get; set; }
    public GradeModel Grade { get; set; }
}
