using Elevate.api.Contracts.Reponses;
using Elevate.api.Contracts.Requests;

namespace Elevate.Domain.Interfaces;

public interface IClimbLocationService
{
    ClimbLocationResponseContract CreateClimbLocation(ClimbLocationRequestContract ClimbLocationRequest);
    ClimbLocationResponseContract? GetClimbLocation(int id);
    List<ClimbLocationResponseContract> GetAllClimbLocations();
    ClimbLocationResponseContract UpdateClimbLocation(int id, ClimbLocationRequestContract ClimbLocationRequest);
    void DeleteClimbLocation(int id);
}
