using System;
using Elevate.Persistentie.Entities;

namespace Elevate.Persistentie.Interfaces;

public interface IClimbLocationRepository
{
    ClimbLocation? GetClimbLocation(int id);
    List<ClimbLocation> GetAllClimbLocations();
    ClimbLocation CreateClimbLocation(ClimbLocation ClimbLocation);
    ClimbLocation UpdateClimbLocation(ClimbLocation ClimbLocation);
    void DeleteClimbLocation(int id);
}
