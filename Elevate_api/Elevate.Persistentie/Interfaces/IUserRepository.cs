using Elevate.Persistentie.Entities;
namespace Elevate.Persistentie.Interfaces;


public interface IUserRepository
{
    User GetUser(int Id);
    List<User> GetAllUsers();
    User CreateUser(User user);

}
