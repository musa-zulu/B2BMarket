namespace B2B.Application.Common.Exceptions;

public sealed class NotFoundException(string entityName, object key) 
    : Exception($"'{entityName}' with key '{key}' was not found.")
{
}

public sealed class ValidationException(IReadOnlyDictionary<string, string[]> errors) 
    : Exception("One or more validation failures have occurred.")
{
    public IReadOnlyDictionary<string, string[]> Errors { get; } = errors;
}

public sealed class ForbiddenAccessException : Exception
{
    public ForbiddenAccessException()
        : base("You do not have permission to access this resource.") { }
}

public sealed class ConflictException(string message) : Exception(message)
{
}
