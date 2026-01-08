using Elevate.Persistentie.Entities;
using Elevate.Persistentie.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Elevate.Persistentie.Repositorys;

public class RouteRepository(ElevateContext dbContext) : IRouteRepository
{
    public Routes CreateRoutes(Routes route)
    {
        dbContext.Route.Add(route);
        dbContext.SaveChanges();
        
        // Reload the route with its related entities
        return dbContext.Route
            .Include(r => r.Grade)
            .Include(r => r.ClimbLocation)
            .First(r => r.Id == route.Id);
    }

    public List<Routes> GetAllRoutes()
    {
        return dbContext.Route
            .Include(r => r.Grade)
            .Include(r => r.ClimbLocation)
            .ToList();
    }

    public List<Routes> GetAllRoutesByLocationId(int locationId)
    {
        return dbContext.Route
            .Include(r => r.Grade)
            .Include(r => r.ClimbLocation)
            .Where(r => r.ClimbLocationId == locationId)
            .ToList();
    }

    public Routes? GetRoutes(int id)
    {
        return dbContext.Route
            .Include(r => r.Grade)
            .Include(r => r.ClimbLocation)
            .FirstOrDefault(r => r.Id == id);
    }
}
