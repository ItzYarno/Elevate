using System;
using Elevate.Persistentie.Entities;
using Elevate.Persistentie.Interfaces;

namespace Elevate.Persistentie.Repositorys;

public class ClimbLocationRepository(ElevateContext dbContext) : IClimbLocationRepository
{
    public ClimbLocation CreateClimbLocation(ClimbLocation climbLocation)
    {
        dbContext.ClimbLocation.Add(climbLocation);
        dbContext.SaveChanges();
        return climbLocation;
    }

    public List<ClimbLocation> GetAllClimbLocations()
    {
        return dbContext.ClimbLocation.ToList();
    }

    public ClimbLocation? GetClimbLocation(int id)
    {
        return dbContext.ClimbLocation.FirstOrDefault(cl => cl.Id == id);
    }

    public ClimbLocation UpdateClimbLocation(int id, ClimbLocation updatedClimbLocation)
    {
        var existingClimbLocation = dbContext.ClimbLocation.FirstOrDefault(cl => cl.Id == id);
        if (existingClimbLocation != null)
        {
            existingClimbLocation.Name = updatedClimbLocation.Name;
            existingClimbLocation.Address = updatedClimbLocation.Address;
            existingClimbLocation.Type = updatedClimbLocation.Type;
            dbContext.SaveChanges();
        }
        return existingClimbLocation!;
    }

    public void DeleteClimbLocation(int id)
    {
        var climbLocation = dbContext.ClimbLocation.FirstOrDefault(cl => cl.Id == id);
        if (climbLocation != null)
        {
            dbContext.ClimbLocation.Remove(climbLocation);
            dbContext.SaveChanges();
        }
    }
}
