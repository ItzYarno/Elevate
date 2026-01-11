// Copyright (c) Duende Software. All rights reserved.
// See LICENSE in the project root for license information.

using System.ComponentModel.DataAnnotations;

namespace Elevate_IdentityServer.Pages.Register;

public class InputModel
{
    [Required(ErrorMessage = "Gebruikersnaam is verplicht")]
    [Display(Name = "Gebruikersnaam")]
    public string? Username { get; set; }

    [Required(ErrorMessage = "E-mail is verplicht")]
    [EmailAddress(ErrorMessage = "Ongeldig e-mailadres")]
    [Display(Name = "E-mail")]
    public string? Email { get; set; }

    [Required(ErrorMessage = "Wachtwoord is verplicht")]
    [StringLength(100, ErrorMessage = "Het {0} moet minimaal {2} en maximaal {1} karakters bevatten.", MinimumLength = 6)]
    [DataType(DataType.Password)]
    [Display(Name = "Wachtwoord")]
    public string? Password { get; set; }

    [DataType(DataType.Password)]
    [Display(Name = "Bevestig wachtwoord")]
    [Compare("Password", ErrorMessage = "Het wachtwoord en bevestigingswachtwoord komen niet overeen.")]
    public string? ConfirmPassword { get; set; }

    public string? ReturnUrl { get; set; }
    public string? Button { get; set; }
}
