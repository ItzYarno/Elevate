namespace Elevate.api.Contracts.Requests;

public class UserLocationRequestContract
{
    public required string UserId { get; set; }
    public int ClimbLocationId { get; set; }
    public bool Main { get; set; }
    public DateTime? LastVisited { get; set; }
    public int GradeId { get; set; }
}
