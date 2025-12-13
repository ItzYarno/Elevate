using System;

namespace Elevate.Domain.Exceptions;

public class MappingExceptions : Exception
{
    public MappingExceptions(string? message = null) : base(message ?? $"This model is invalid") { }
}

public class InvalidUserModelException : MappingExceptions
{
    public InvalidUserModelException() : base("Invalid ProductModel") { }
    public InvalidUserModelException(string message) : base(message) { }
}
