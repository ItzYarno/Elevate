using System;
using System.Data.Common;
using Elevate.Persistentie.Entities;
using Elevate.Persistentie.Interfaces;

namespace Elevate.Persistentie.Repositorys;

public class UserRepository(ElevateContext dbContext) : IUserRepository
{
    public User? GetUser(int Id)
    {
        return dbContext.User.FirstOrDefault(u => u.Id == Id);
    }

    public List<User> GetAllUsers()
    {
        return dbContext.User.ToList();
    }

    public User CreateUser(User user)
    {
        dbContext.User.Add(user);
        dbContext.SaveChanges();
        return user;
    }
}
