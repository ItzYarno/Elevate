using System;

namespace Elevate.api.Contracts.Reponses;

public class ClimbStatsResponsecontract
{
    public String? ClimbLevel { get; set; }
    public int? CompletedProjects { get; set; }
    public int? ActiveProjects { get; set; }
}
