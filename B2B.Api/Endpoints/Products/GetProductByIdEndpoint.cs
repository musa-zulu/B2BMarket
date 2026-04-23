using B2B.Application.Products.Commands.DTOs;
using B2B.Application.Products.Commands.Queries.GetProductById;
using B2B.Domain.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace B2B.Api.Endpoints.Products;

public sealed class GetProductByIdEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/products/{id:guid}", async (
            Guid id,
            ISender mediator,
            CancellationToken ct) =>
        {
            try
            {
                var product = await mediator.Send(new GetProductByIdQuery(id), ct);
                return Results.Ok(product);
            }
            catch (ProductNotFoundException ex)
            {
                return Results.Problem(new ProblemDetails
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "Product not found.",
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
        .WithName("GetProductById")
        .RequireAuthorization("Authenticated")
        .Produces<ProductDto>()
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .Produces<ProblemDetails>(StatusCodes.Status500InternalServerError);
    }
}
