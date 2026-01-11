namespace Elevate.Domain.Model;

public class AttemptModel
{
    public int? Id { get; set; }
    public int ProjectId { get; set; }
    public int? SessionId { get; set; }
    public Results Results { get; set; }
    public int AttemptNumber { get; set; }
    public ProjectModel Project { get; set; }
    public SessionModel? Session { get; set; }
    public DateTime AttemptDate { get; set; }
}
