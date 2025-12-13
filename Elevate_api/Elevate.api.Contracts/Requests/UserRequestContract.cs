namespace Elevate.api.Contracts.Requests;

public class UserRequestContract
{
    public required string Email { get; set; }
    public required string Wachtwoord { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? DisplayName { get; set; }
}