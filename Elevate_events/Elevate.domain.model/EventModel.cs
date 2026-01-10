using System;

namespace Elevate.domain.model;

public class EventModel
{
    public string? Id { get; set; }
    public int ClimbLocationId { get; set; }
    public DateTime DateTime { get; set; }
    public string Discription { get; set; } = string.Empty;
    public int Duration { get; set; }
}
