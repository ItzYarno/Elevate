namespace Elevate.api.Contracts.Reponses;

public class AttemptResponseContract
{
    public required int Id { get; set; }
    public required int ProjectId { get; set; }
    public required int SessionId { get; set; }
    public required string Results { get; set; }
    public required int AttemptNumber { get; set; }
    public required ProjectResponseContract Project { get; set; }
    public required SessionResponseContract Session { get; set; }
}
