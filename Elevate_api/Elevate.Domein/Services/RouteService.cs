using System;
using System.Linq;
using Elevate.api.Contracts.Reponses;
using Elevate.Domain.Interfaces;
using Elevate.Persistentie.Interfaces;
using Elevate.Domain.Mapping;
using Elevate.api.Contracts.Requests;

namespace Elevate.Domain.Services;

public class RouteService(IRouteRepository routeRepository, IClimbLocationService climbLocationService) : IRouteService
{
    public RouteResponseContract CreateRoute(RouteRequestContract routeRequest)
    {
        if (routeRequest.CreateAt == null)
        {
            routeRequest.CreateAt = DateTime.Now;
        }

        var location = climbLocationService.GetClimbLocation(routeRequest.ClimbLocationId);
        if (location == null)
        {
            throw new KeyNotFoundException($"ClimbLocation met id {routeRequest.ClimbLocationId} bestaat niet");
        }

        var routeEntity = routeRequest.AsEntity();
        var createdRoute = routeRepository.CreateRoutes(routeEntity);
        return createdRoute.AsModel().AsResponseC();
    }

    public List<RouteResponseContract> GetAllRoutes()
    {
        return routeRepository.GetAllRoutes().Select(r => r.AsModel().AsResponseC()).ToList();
    }

    public List<RouteResponseContract> GetAllRoutesByLocationId(int locationId)
    {
        return routeRepository.GetAllRoutesByLocationId(locationId).Select(r => r.AsModel().AsResponseC()).ToList();
    }

    public RouteResponseContract? GetRoute(int id)
    {
        var route = routeRepository.GetRoutes(id);
        return route?.AsModel().AsResponseC();
    }
}
