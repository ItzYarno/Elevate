using Elevate.api.Contracts.Reponses;
using Elevate.api.Contracts.Requests;


namespace Elevate.Domain.Interfaces;

public interface IUserService
{
    UserResponseContract? GetUser(int Id);
    List<UserResponseContract> GetAllUsers();
    UserResponseContract CreateUser(UserRequestContract user);
}
