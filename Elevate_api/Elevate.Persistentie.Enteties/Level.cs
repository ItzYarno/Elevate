using System;
using System.ComponentModel.DataAnnotations;

namespace Elevate.Persistentie.Entities;

public class Level
{
    public int Id { get; set; }
    [MaxLength(2000)]
    public string? Name { get; set; }
    [MaxLength(2000)]
    public string? Color { get; set; }
}
