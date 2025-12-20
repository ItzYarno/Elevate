using System;
using System.Linq;
using Elevate.api.Contracts.Reponses;
using Elevate.Domain.Interfaces;
using Elevate.Persistentie.Interfaces;
using Elevate.Domain.Mapping;
using Elevate.api.Contracts.Requests;

namespace Elevate.Domain.Services;

public class RouteService(IRouteRepository routeRepository) : IRouteService
{
    public RouteResponseContract CreateRoute(RouteRequestContract RouteRequest)
        {
        if (RouteRequest.CreateAt == null)
        {
            RouteRequest.CreateAt = DateTime.Now;
        }
        var routeEntity = RouteRequest.AsEntity();
        var createdRoute = routeRepository.CreateRoutes(routeEntity);
        return createdRoute.AsModel().AsResponseC();
    }

    public List<RouteResponseContract> GetAllRoutes()
    {
        return routeRepository.GetAllRoutes().Select(r => r.AsModel().AsResponseC()).ToList();
    }

    public RouteResponseContract? GetRoute(int id)
    {
        var route = routeRepository.GetRoutes(id);
        return route?.AsModel().AsResponseC();
    }
}
