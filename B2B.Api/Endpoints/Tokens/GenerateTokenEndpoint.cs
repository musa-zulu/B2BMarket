using B2B.Api.DTOs;
using B2B.Application.Auth.Commands.GenerateToken;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace B2B.Api.Endpoints.Tokens;

public sealed class GenerateTokenEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/tokens/generate", async (
            GenerateTokenRequest request,
            ISender mediator,
            CancellationToken ct) =>
        {
            try
            {
                var result = await mediator.Send(
                    new GenerateTokenCommand(request.UserId, request.Email, request.Role), ct);

                return Results.Ok(new
                {
                    token = result.Token,
                    userId = request.UserId,
                    email = request.Email,
                    role = request.Role,
                    expiresIn = "60 minutes"
                });
            }
            catch (ValidationException ex)
            {
                return Results.Problem(new ProblemDetails
                {
                    Status = StatusCodes.Status400BadRequest,
                    Title = "Validation failed.",
                    Detail = "One or more fields are invalid.",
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
        .WithTags("Tokens")
        .WithName("GenerateToken")
        .AllowAnonymous()
        .Produces<object>()
        .Produces<ProblemDetails>(StatusCodes.Status400BadRequest)
        .Produces<ProblemDetails>(StatusCodes.Status500InternalServerError);
    }
}

