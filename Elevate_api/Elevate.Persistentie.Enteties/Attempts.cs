using System;

namespace Elevate.Persistentie.Entities;

public class Attempt
{
    public int Id { get; set; }
    public int Project_Id { get; set; }
    public int Session_Id { get; set; }
    public Results Results { get; set; }

    public Project Project { get; set; } = null!;
    public Session Session { get; set; } = null!;
}


