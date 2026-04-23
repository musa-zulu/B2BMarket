using B2B.Application.Products.Commands.CreateProduct;
using B2B.Domain.Exceptions;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace B2B.Api.Endpoints.Products;

public sealed class CreateProductEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/products", async (
            CreateProductCommand command,
            ISender mediator,
            CancellationToken ct) =>
        {
            try
            {
                var id = await mediator.Send(command, ct);
                return Results.CreatedAtRoute("GetProductById", new { id }, new { id });
            }
            catch (ValidationException ex)
            {
                return Results.Problem(new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Validation failed.",
                    Detail = "One or more validation errors occurred.",
                    Extensions = new Dictionary<string, object?>
                    {
                        ["errors"] = ex.Errors
                            .GroupBy(e => e.PropertyName)
                            .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray())
                    }
                });
            }
            catch (DuplicateSkuException ex)
            {
                return Results.Problem(new ProblemDetails
                {
                    Status = StatusCodes.Status409Conflict,
                    Title = "Duplicate SKU.",
                    Detail = ex.Message
                });
            }
            catch (Exception ex)
            {
                return Results.Problem(new ProblemDetails
                {
                    Status = StatusCodes.Status500InternalServerError,
                    Title = "Unexpected error.",
                    Detail = ex.Message
                });
            }
        })
        .WithTags("Products")
        .WithName("CreateProduct")
        .RequireAuthorization("AdminOnly")
        .Produces<object>(StatusCodes.Status201Created)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .Produces<ProblemDetails>(StatusCodes.Status403Forbidden)
        .Produces<ProblemDetails>(StatusCodes.Status409Conflict)
        .Produces<ProblemDetails>(StatusCodes.Status500InternalServerError);
    }
}