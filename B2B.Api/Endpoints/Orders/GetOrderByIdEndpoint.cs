using B2B.Application.Orders.Commands.DTOs;
using B2B.Application.Orders.Commands.Queries.GetOrderById;
using B2B.Domain.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace B2B.Api.Endpoints.Orders;

public sealed class GetOrderByIdEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/v1/orders/{id:guid}", async (
            Guid id,
            ISender mediator,
            HttpContext httpContext,
            CancellationToken ct) =>
        {
            try
            {
                var callerRef = httpContext.User.FindFirst("sub")?.Value ?? string.Empty;
                var isAdmin = httpContext.User.IsInRole("admin");

                var order = await mediator.Send(new GetOrderByIdQuery(id, callerRef, isAdmin), ct);
                return Results.Ok(order);
            }
            catch (OrderNotFoundException ex)
            {
                return Results.Problem(new ProblemDetails
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "Order not found.",
                    Detail = ex.Message
                });
            }
            catch (UnauthorizedOrderAccessException ex)
            {
                return Results.Problem(new ProblemDetails
                {
                    Status = StatusCodes.Status403Forbidden,
                    Title = "Access denied.",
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
        .WithTags("Orders")
        .WithName("GetOrderById")
        .RequireAuthorization("Authenticated")
        .Produces<OrderDto>()
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .Produces<ProblemDetails>(StatusCodes.Status403Forbidden)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .Produces<ProblemDetails>(StatusCodes.Status500InternalServerError);
    }
}