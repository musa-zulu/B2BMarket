using B2B.Application.Common.Models;
using B2B.Application.Products.Commands.DTOs;
using B2B.Application.Products.Commands.Queries.BrowseProducts;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace B2B.Api.Endpoints.Products;

public sealed class BrowseProductsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/products", async (
            ISender mediator,
            CancellationToken ct,
            string? searchTerm = null,
            string? category = null,
            string sortBy = "name",
            bool ascending = true,
            int page = 1,
            int pageSize = 20) =>
        {
            try
            {
                var result = await mediator.Send(
                    new BrowseProductsQuery(searchTerm, category, sortBy, ascending, page, pageSize), ct);
                return Results.Ok(result);
            }
            catch (ValidationException ex)
            {
                return Results.Problem(new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Validation failed.",
                    Detail = "One or more query parameters are invalid.",
                    Extensions = new Dictionary<string, object?>
                    {
                        ["errors"] = ex.Errors
                            .GroupBy(e => e.PropertyName)
                            .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray())
                    }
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
        .WithName("BrowseProducts")
        .RequireAuthorization("Authenticated")
        .Produces<PagedResult<ProductDto>>()
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .Produces<ProblemDetails>(StatusCodes.Status500InternalServerError);
    }
}