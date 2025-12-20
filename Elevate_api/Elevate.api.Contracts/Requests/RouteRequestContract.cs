using System;

namespace Elevate.api.Contracts.Requests;

public class RouteRequestContract
{
    public required int GradeId { get; set; }
    public required int ClimbLocationId { get; set; }
    public required string Name { get; set; }
    public DateTime? CreateAt { get; set; }
    public required double PosX { get; set; }
    public required double PosY { get; set; }
}
