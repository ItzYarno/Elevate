using System;

namespace Elevate.Storage.repository;

public class EventRepositoryOptions
{
    public string Connectionstring { get; set; }
    public string DatabaseName { get; set; }
    public string ContainerName { get; set; }
}
