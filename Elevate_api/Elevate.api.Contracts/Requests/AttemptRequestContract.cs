namespace Elevate.api.Contracts.Requests;

public class AttemptRequestContract
{
    public required int ProjectId { get; set; }
    public required int SessionId { get; set; }
    public required string Results { get; set; }
    public required int AttemptNumber { get; set; }
}
