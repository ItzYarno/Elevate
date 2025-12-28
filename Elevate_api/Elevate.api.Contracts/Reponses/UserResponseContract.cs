namespace Elevate.api.Contracts.Reponses;

public class UserResponseContract
{
    public string Id { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Email { get; set; }
    public string? DisplayName { get; set; }
    public DateTime CreatedAt { get; set; }
}
