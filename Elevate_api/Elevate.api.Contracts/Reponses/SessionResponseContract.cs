namespace Elevate.api.Contracts.Reponses;

public class SessionResponseContract
{
    public required int Id { get; set; }
    public DateTime? StartSession { get; set; }
    public DateTime? EndSession { get; set; }
    public required string UserId { get; set; }
    public required int ClimbLocationId { get; set; }
    public required UserResponseContract User { get; set; }
    public required ClimbLocationResponseContract ClimbLocation { get; set; }
}
