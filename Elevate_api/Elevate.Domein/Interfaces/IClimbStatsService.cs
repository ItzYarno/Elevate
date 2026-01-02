using System;
using Elevate.api.Contracts.Reponses;
using Elevate.api.Contracts.Requests;

namespace Elevate.Domain.Interfaces;

public interface IClimbStatsService
{
    ClimbStatsResponsecontract GetFullClimbStats(string userId);
}
