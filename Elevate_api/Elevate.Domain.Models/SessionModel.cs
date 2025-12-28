namespace Elevate.Domain.Model;

public class SessionModel
{
    public int? Id { get; set; }
    public DateTime? StartSession { get; set; }
    public DateTime? EndSession { get; set; }
    public string UserId { get; set; }
    public int ClimbLocationId { get; set; }
    public UserModel User { get; set; }
    public ClimbLocationModel ClimbLocation { get; set; }
}
