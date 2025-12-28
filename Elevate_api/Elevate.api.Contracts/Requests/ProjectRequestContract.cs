using System;

namespace Elevate.api.Contracts.Requests;

public class ProjectRequestContract
{
    public required string UserId { get; set; }
    public required int RouteId { get; set; }
    public DateTime? DateStarted { get; set; }
    public DateTime? DateFinished { get; set; }
}
