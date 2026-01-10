using System;

namespace Elevate.api.contracts.Request;

public record EventRequestContract
(
    int ClimbLocationId,
    DateTime DateTime,
    string Discription,
    int Duration
);
