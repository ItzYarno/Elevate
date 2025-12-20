using System;
using Elevate.Persistentie.Entities;

namespace Elevate.Persistentie.Interfaces;

public interface IRouteRepository
{
    Routes? GetRoutes(int id);
    List<Routes> GetAllRoutes();
    Routes CreateRoutes(Routes route);
}
