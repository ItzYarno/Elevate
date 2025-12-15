using System;

namespace Elevate.api.Contracts.Requests;

public class UserLocationRequestContract
{
    public int LocationId { get; set; }
    public bool Main { get; set; }
    public DateTime? LastVisited { get; set; }
    
}
