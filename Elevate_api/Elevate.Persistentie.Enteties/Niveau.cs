using System;
using System.ComponentModel.DataAnnotations;

namespace Elevate.Persistentie.Entities;

public class Niveau
{
    public int Id { get; set; }
    [MaxLength(2000)]
    public string? Naam { get; set; }
    [MaxLength(2000)]
    public string? Color { get; set; }
}
