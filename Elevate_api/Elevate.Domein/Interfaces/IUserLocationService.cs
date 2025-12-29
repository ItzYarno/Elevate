using Elevate.api.Contracts.Reponses;
using Elevate.api.Contracts.Requests;

namespace Elevate.Domain.Interfaces;

public interface IUserLocationService
{
    UserLocationResponseContract CreateUserLocation(UserLocationRequestContract request);
    List<UserLocationResponseContract> GetUserLocations(string userId);
    UserLocationResponseContract? GetUserLocation(int id, string userId);
    UserLocationResponseContract UpdateUserLocation(int id, UserLocationRequestContract request, string userId);
    void DeleteUserLocation(int id, string userId);
}
