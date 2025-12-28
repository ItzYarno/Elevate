using System;
using Elevate.api.Contracts.Reponses;
using Elevate.api.Contracts.Requests;
using Elevate.Domain.Model;
using Elevate.Persistentie.Entities;

namespace Elevate.Domain.Mapping;

public static class UserMapping
{
    public static UserResponseContract AsResponseC(this UserModel userModel)
    {
        return new UserResponseContract
        {
            Id = userModel.Id ?? string.Empty,
            FirstName = userModel.FirstName,
            LastName = userModel.LastName,
            DisplayName = userModel.DisplayName,
            CreatedAt = (DateTime)userModel.CreatedAt!,
            Email = userModel.Email,
        };
    }

    public static UserModel AsModel(this UserRequestContract userRequest)
    {
        return new UserModel
        {
            FirstName = userRequest.FirstName,
            LastName = userRequest.LastName,
            Password = userRequest.Password,
            DisplayName = userRequest.DisplayName,
            Email = userRequest.Email,
        };
    }

    public static UserModel AsModel(this User user)
    {
        return new UserModel
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            DisplayName = user.DisplayName,
            CreatedAt = user.CreatedAt
        };
    }

    public static User AsEntity(this UserModel userModel)
    {
        return new User
        {
            Id = userModel.Id ?? string.Empty,
            FirstName = userModel.FirstName,
            LastName = userModel.LastName,
            Email = userModel.Email,
            DisplayName = userModel.DisplayName,
            Password = userModel.Password
        };
    }
}
