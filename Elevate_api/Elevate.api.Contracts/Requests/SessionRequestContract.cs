using System;

namespace Elevate.api.Contracts.Requests;

public class SessionRequestContract
{
    public required string UserId { get; set; }
    public required int ClimbLocationId { get; set; }
    public DateTime? StartSession { get; set; }
    public DateTime? EndSession { get; set; }
    public bool IsActive { get; set; }
}
