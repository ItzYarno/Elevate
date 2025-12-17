using System;
using System.ComponentModel.DataAnnotations;

namespace Elevate.Persistentie.Entities;

public class Grade
{
    public int Id { get; set; }
    [MaxLength(2000)]
    public string? Name { get; set; }
    [MaxLength(2000)]
    public string? Color { get; set; }

    public ICollection<Routes> Routes { get; set; } = new List<Routes>();
    public ICollection<UserLocation> UserLocations { get; set; } = new List<UserLocation>();
}
