namespace Elevate.api.Contracts.Reponses;

public class UserLocationResponseContract
{
    public int Id { get; set; }
    public string UserId { get; set; }
    public int ClimbLocationId { get; set; }
    public bool Main { get; set; }
    public DateTime? LastVisited { get; set; }
    public int GradeId { get; set; }
    public required ClimbLocationResponseContract ClimbLocation { get; set; }
    public required GradeResponseContract Grade { get; set; }
}
