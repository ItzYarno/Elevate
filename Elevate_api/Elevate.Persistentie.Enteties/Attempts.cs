using System;
using Elevate.Domain.Model;

namespace Elevate.Persistentie.Entities;

public class Attempt
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public int? SessionId { get; set; }
    public Results Results { get; set; }
    public int AttemptNumber { get; set; }
    public Project Project { get; set; } = null!;
    public Session? Session { get; set; }
    public DateTime AttemptDate { get; set; }
}


