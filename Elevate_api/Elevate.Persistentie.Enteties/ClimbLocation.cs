using System;
using System.ComponentModel.DataAnnotations;
using Elevate.Domain.Model;

namespace Elevate.Persistentie.Entities;

public class ClimbLocation
{
    public int Id { get; set; }
    [MaxLength(2000)]
    public string? Name { get; set; }
    [MaxLength(2000)]
    public string? Address { get; set; }
    public ClimbVariant Type { get; set; }
    public required string Url { get; set; }
    public ICollection<Routes> Routes { get; set; } = new List<Routes>();
    public ICollection<Session> Sessions { get; set; } = new List<Session>();
    public ICollection<UserLocation> UserLocations { get; set; } = new List<UserLocation>();
}
