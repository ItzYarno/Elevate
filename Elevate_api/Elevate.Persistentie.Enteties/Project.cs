using System;
using Elevate.Domain.Model;

namespace Elevate.Persistentie.Entities;

public class Project
{
    public int Id { get; set; }
    
    public DateTime DateStarted { get; set; }

    public DateTime? DateFinished { get; set; }

    public Results Results { get; set; }

    public required string UserId { get; set; }

    public int RouteId { get; set; }

    public Routes Route { get; set; } = null!;

    public ICollection<Attempt> Attempts { get; set; } = new List<Attempt>();
}

