using B2B.Application.Orders.Commands.DTOs;
using B2B.Application.Orders.Commands.Queries.GetCustomerOrders;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace B2B.Api.Endpoints.Orders;

public sealed class GetCustomerOrdersEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/orders/my", async (
            ISender mediator,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            try
            {
                var customerRef = httpContext.User.FindFirst("sub")?.Value;

                if (string.IsNullOrWhiteSpace(customerRef))
                    return Results.Problem(new ProblemDetails
                    {
                        Status = StatusCodes.Status401Unauthorized,
                        Title = "Unauthorized.",
                        Detail = "Token is missing the 'sub' claim."
                    });

                var orders = await mediator.Send(new GetCustomerOrdersQuery(customerRef), ct);
                return Results.Ok(orders);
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
        .WithTags("Orders")
        .WithName("GetCustomerOrders")
        .RequireAuthorization("CustomerOnly")
        .Produces<List<OrderDto>>()
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .Produces<ProblemDetails>(StatusCodes.Status403Forbidden)
        .Produces<ProblemDetails>(StatusCodes.Status500InternalServerError);
    }
}