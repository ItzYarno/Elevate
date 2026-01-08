using System;
using Elevate.api.Contracts.Reponses;
using Elevate.api.Contracts.Requests;

namespace Elevate.Domain.Interfaces;

public interface IRouteService
{
    RouteResponseContract CreateRoute(RouteRequestContract RouteRequest);
    RouteResponseContract? GetRoute(int id);
    List<RouteResponseContract> GetAllRoutes();
    List<RouteResponseContract> GetAllRoutesByLocationId(int locationId);
}
