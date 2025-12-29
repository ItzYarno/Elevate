using System.Collections.Generic;
using Elevate.Persistentie.Entities;

namespace Elevate.Persistentie.Interfaces;

public interface IUserLocationRepository
{
    UserLocation CreateUserLocation(UserLocation userLocation);
    List<UserLocation> GetUserLocations(string userId);
    UserLocation? GetUserLocation(int id);
    UserLocation UpdateUserLocation(UserLocation userLocation);
    void DeleteUserLocation(int id);
}
