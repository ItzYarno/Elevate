using System;
using Elevate.Persistentie.Entities;

namespace Elevate.Persistentie.Interfaces;

public interface IRouteRepository
{
    Routes? GetRoutes(int id);
    List<Routes> GetAllRoutes();
    List<Routes> GetAllRoutesByLocationId(int locationId);
    Routes CreateRoutes(Routes route);
}
