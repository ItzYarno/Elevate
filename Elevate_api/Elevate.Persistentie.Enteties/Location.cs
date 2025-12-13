using System;
using System.ComponentModel.DataAnnotations;

namespace Elevate.Persistentie.Entities;

public class Location
{
    public int Id { get; set; }
    [MaxLength(2000)]
    public string? Name { get; set; }
    public int Stars { get; set; }
    [MaxLength(2000)]
    public string? Address { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    [MaxLength(2000)]
    public string? Type { get; set; }

    public ICollection<Routes> Routes { get; set; } = new List<Routes>();
    public ICollection<Session> Sessions { get; set; } = new List<Session>();
}
