using System;
using Elevate.Persistentie.Entities;
using Elevate.Persistentie.Interfaces;

namespace Elevate.Persistentie.Repositorys;

public class ClimbLocationRepository(ElevateContext dbContext) : IClimbLocationRepository
{
    public ClimbLocation CreateClimbLocation(ClimbLocation ClimbLocation)
    {
        dbContext.ClimbLocation.Add(ClimbLocation);
        dbContext.SaveChanges();
        return ClimbLocation;
    }

    public List<ClimbLocation> GetAllClimbLocations()
    {
        return dbContext.ClimbLocation.ToList();
    }

    public ClimbLocation? GetClimbLocation(int id)
    {
        return dbContext.ClimbLocation.FirstOrDefault(cl => cl.Id == id);
    }
}
