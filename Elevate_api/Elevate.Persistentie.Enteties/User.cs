using System;
using System.ComponentModel.DataAnnotations;

namespace Elevate.Persistentie.Entities;

public class User
{
    public int Id { get; set; }

    [MaxLength(2000)]
    public string FirstName { get; set; }

    [MaxLength(2000)]
    public string LastName { get; set; }

    [MaxLength(2000)]
    public string Email { get; set; }

    [MaxLength(2000)]
    public string Password { get; set; }
    
    [MaxLength(2000)]
    public string? DisplayName { get; set; }
    public DateTime CreatedAt { get; set; }

    public ICollection<Project> Projects { get; set; } = new List<Project>();
    public ICollection<Session> Sessions { get; set; } = new List<Session>();
    public ICollection<UserLocation> UserLocations { get; set; } = new List<UserLocation>();
}
