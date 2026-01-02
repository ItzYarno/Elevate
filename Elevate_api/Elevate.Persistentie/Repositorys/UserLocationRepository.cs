using System.Collections.Generic;
using System.Linq;
using Elevate.Persistentie.Entities;
using Elevate.Persistentie.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Elevate.Persistentie.Repositorys;

public class UserLocationRepository(ElevateContext dbContext) : IUserLocationRepository
{
    public UserLocation CreateUserLocation(UserLocation userLocation)
    {
        dbContext.UserLocation.Add(userLocation);
        dbContext.SaveChanges();
        return dbContext.UserLocation
            .Include(ul => ul.ClimbLocation)
            .Include(ul => ul.Grade)
            .First(ul => ul.Id == userLocation.Id);
    }

    public List<UserLocation> GetUserLocations(string userId)
    {
        return dbContext.UserLocation
            .Include(ul => ul.ClimbLocation)
            .Include(ul => ul.Grade)
            .Where(ul => ul.UserId.Equals(userId))
            .ToList();
    }

    public UserLocation? GetUserLocation(int id)
    {
        return dbContext.UserLocation
            .Include(ul => ul.ClimbLocation)
            .Include(ul => ul.Grade)
            .FirstOrDefault(ul => ul.Id == id);
    }

    public UserLocation UpdateUserLocation(UserLocation userLocation)
    {
        dbContext.UserLocation.Update(userLocation);
        dbContext.SaveChanges();
        return dbContext.UserLocation
            .Include(ul => ul.ClimbLocation)
            .Include(ul => ul.Grade)
            .First(ul => ul.Id == userLocation.Id);
    }

    public void DeleteUserLocation(int id)
    {
        var entity = dbContext.UserLocation.Find(id);
        if (entity != null)
        {
            dbContext.UserLocation.Remove(entity);
            dbContext.SaveChanges();
        }
    }
}
