using System;

namespace Elevate.api.contracts.Response;

public record EventResponseContract
(
    string Id,
    string Name,
    int ClimbLocationId,
    DateTime DateTime,
    string Discription,
    int Duration
);
