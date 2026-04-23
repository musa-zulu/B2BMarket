using B2B.Api.DTOs;
using B2B.Application.Orders.Commands.DTOs;
using B2B.Application.Orders.Commands.SubmitOrder.SubmitOrderCommand;
using B2B.Domain.Exceptions;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace B2B.Api.Endpoints.Orders;

public sealed class SubmitOrderEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/orders", async (
            SubmitOrderRequest request,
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

                var command = new SubmitOrderCommand(
                    customerRef,
                    request.Items
                        .Select(i => new OrderLineItem(i.ProductId, i.Quantity))
                        .ToList());

                var orderId = await mediator.Send(command, ct);
                return Results.CreatedAtRoute("GetOrderById", new { id = orderId }, new { id = orderId });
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
            catch (ProductNotFoundException ex)
            {
                return Results.Problem(new ProblemDetails
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "Product not found.",
                    Detail = ex.Message
                });
            }
            catch (InsufficientStockException ex)
            {
                return Results.Problem(new ProblemDetails
                {
                    Status = StatusCodes.Status409Conflict,
                    Title = "Insufficient stock.",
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
        .WithName("SubmitOrder")
        .RequireAuthorization("CustomerOnly")
        .Produces<object>(StatusCodes.Status201Created)
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status401Unauthorized)
        .Produces<ProblemDetails>(StatusCodes.Status403Forbidden)
        .Produces<ProblemDetails>(StatusCodes.Status404NotFound)
        .Produces<ProblemDetails>(StatusCodes.Status409Conflict)
        .Produces<ProblemDetails>(StatusCodes.Status500InternalServerError);
    }
}