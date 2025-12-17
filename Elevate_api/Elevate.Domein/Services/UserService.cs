using System;
using Elevate.api.Contracts.Reponses;
using Elevate.api.Contracts.Requests;
using Elevate.Domain.Interfaces;
using Elevate.Persistentie.Interfaces;
using Elevate.Domain.Mapping;

namespace Elevate.Domain.Services;

public class UserService(IUserRepository userRepository) : IUserService
{
    public UserResponseContract? GetUser(int Id)
    {
        return userRepository.GetUser(Id).AsModel().AsReponseC();
    }

    public List<UserResponseContract> GetAllUsers()
    {
        return userRepository.GetAllUsers()
            .Select(user => user.AsModel().AsReponseC())
            .ToList();
    }

    public UserResponseContract CreateUser(UserRequestContract user)
    {
        return userRepository.CreateUser(user.AsModel().AsEntity())
            .AsModel()
            .AsReponseC();
    }
}
