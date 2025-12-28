namespace Elevate.Domain.Model;

public class UserModel
{
    public string? Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string? Password { get; set; }
    public string? DisplayName { get; set; }
    public DateTime? CreatedAt { get; set; }
}
