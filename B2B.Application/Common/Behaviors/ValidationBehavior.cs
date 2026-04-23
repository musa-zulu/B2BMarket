using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;

namespace B2B.Application.Common.Behaviors;

public sealed class ValidationBehavior<TRequest, TResponse>(
    IEnumerable<IValidator<TRequest>> _validators,
    ILogger<ValidationBehavior<TRequest, TResponse>> _logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!_validators.Any())
            return await next();

        var context = new ValidationContext<TRequest>(request);

        var validationResults = await Task.WhenAll(
            _validators.Select(v => v.ValidateAsync(context, cancellationToken)));

        var failures = validationResults
            .SelectMany(r => r.Errors)
            .Where(f => f is not null)
            .ToList();

        if (failures.Count == 0)
            return await next();

        _logger.LogWarning(
            "Validation failed for {RequestType} with {FailureCount} error(s): {@Errors}",
            typeof(TRequest).Name,
            failures.Count,
            failures.Select(f => new { f.PropertyName, f.ErrorMessage }));

        var errors = failures
            .GroupBy(
                f => f.PropertyName,
                f => f.ErrorMessage,
                StringComparer.OrdinalIgnoreCase)
            .ToDictionary(
                g => g.Key,
                g => g.ToArray(),
                StringComparer.OrdinalIgnoreCase);

        throw new ValidationException((IEnumerable<FluentValidation.Results.ValidationFailure>)errors);
    }
}