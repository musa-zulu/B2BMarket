using B2B.Domain.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace B2B.Api.Middleware;

public sealed class ExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception for {Method} {Path}",
                context.Request.Method, context.Request.Path);

            await WriteResponseAsync(context, ex);
        }
    }

    private static Task WriteResponseAsync(HttpContext context, Exception ex)
    {
        var (statusCode, title, detail, extensions) = ex switch
        {
            ValidationException ve => (
                StatusCodes.Status400BadRequest,
                "Validation failed.",
                "One or more validation errors occurred.",
                (object)ve.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(e => e.ErrorMessage).ToArray())),

            DuplicateSkuException de => (
                StatusCodes.Status409Conflict,
                "Duplicate SKU.",
                de.Message,
                (object?)null),

            InsufficientStockException ise => (
                StatusCodes.Status409Conflict,
                "Insufficient stock.",
                ise.Message,
                (object?)null),

            ProductNotFoundException pne => (
                StatusCodes.Status404NotFound,
                "Product not found.",
                pne.Message,
                (object?)null),

            OrderNotFoundException one => (
                StatusCodes.Status404NotFound,
                "Order not found.",
                one.Message,
                (object?)null),

            UnauthorizedOrderAccessException => (
                StatusCodes.Status403Forbidden,
                "Access denied.",
                "You are not authorised to access this order.",
                (object?)null),

            _ => (
                StatusCodes.Status500InternalServerError,
                "An unexpected error occurred.",
                "Please try again later.",
                (object?)null)
        };

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail,
            Instance = context.Request.Path
        };

        if (extensions is not null)
            problem.Extensions["errors"] = extensions;

        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = statusCode;

        return context.Response.WriteAsync(
            JsonSerializer.Serialize(problem, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            }));
    }
}