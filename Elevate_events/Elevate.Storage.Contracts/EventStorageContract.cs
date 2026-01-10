using System;

namespace Elevate.Storage.Contracts;

public record EventStorageContract
(
    string id,
    string name,
    int climbLocationId,
    DateTime dateTime,
    string discription,
    int duration
);
