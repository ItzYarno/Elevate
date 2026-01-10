using System;

namespace Elevate.api.contracts.Response;

public record EventResponseContract
(
    string Id,
    int ClimbLocationId,
    DateTime DateTime,
    string Discription,
    int Duration
);
