using System;

namespace Elevate.Domain.Exceptions;

public abstract class DomainModelException : Exception
{
    public DomainModelException(string? message = null) : base(message ?? "This domain model is invalid") { }
}

public class InvalidDomainModelException : DomainModelException
{
    public InvalidDomainModelException() : base("Invalid domain model") { }
    public InvalidDomainModelException(string message) : base(message) { }
}

public class DomainModelNotFoundException : DomainModelException
{
    public DomainModelNotFoundException() : base("Domain model not found") { }
    public DomainModelNotFoundException(string message) : base(message) { }
}
