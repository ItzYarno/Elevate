using System;

namespace Elevate.api.contracts.Request;

public record EventRequestContract
(
    string Name,
    int ClimbLocationId,
    DateTime DateTime,
    string Discription,
    int Duration
);
