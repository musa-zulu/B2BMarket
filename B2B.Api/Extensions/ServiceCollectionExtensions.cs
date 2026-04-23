using B2B.Application.Common.Behaviors;
using B2B.Application.Products.Commands.CreateProduct;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Text.Json;

namespace B2B.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(CreateProductCommand).Assembly);
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        });

        services.AddValidatorsFromAssembly(
            typeof(CreateProductCommand).Assembly,
            lifetime: ServiceLifetime.Scoped);

        return services;
    }

    public static IServiceCollection AddJwtAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var jwtSection = configuration.GetSection("JwtSettings");

        var secret = jwtSection["Secret"]
            ?? throw new InvalidOperationException("JwtSettings:Secret is not configured.");

        var issuer = jwtSection["Issuer"] ?? "b2b-api";
        var audience = jwtSection["Audience"] ?? "b2b-clients";

        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));

        services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultForbidScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = issuer,
                    ValidAudience = audience,
                    IssuerSigningKey = signingKey,
                    RoleClaimType = "role",
                    NameClaimType = "sub",
                    ClockSkew = TimeSpan.Zero
                };

                options.Events = new JwtBearerEvents
                {
                    OnAuthenticationFailed = ctx =>
                    {
                        var logger = ctx.HttpContext.RequestServices
                            .GetRequiredService<ILogger<JwtBearerEvents>>();

                        var reason = ctx.Exception switch
                        {
                            SecurityTokenExpiredException => "Token has expired.",
                            SecurityTokenInvalidIssuerException => "Token issuer is invalid. " +
                                $"Expected: '{issuer}'.",
                            SecurityTokenInvalidAudienceException => "Token audience is invalid. " +
                                $"Expected: '{audience}'.",
                            SecurityTokenInvalidSignatureException => "Token signature is invalid. " +
                                "Ensure the token was signed with the correct secret.",
                            _ => $"Token validation failed: {ctx.Exception.Message}"
                        };

                        logger.LogWarning("JWT authentication failed: {Reason}", reason);
                        ctx.HttpContext.Items["AuthFailureReason"] = reason;

                        return Task.CompletedTask;
                    },

                    OnChallenge = async ctx =>
                    {
                        ctx.HandleResponse();

                        var reason = ctx.HttpContext.Items.TryGetValue(
                            "AuthFailureReason", out var r) && r is string s
                            ? s
                            : "Authentication required. Provide a valid Bearer token in the " +
                              "Authorization header.";

                        var problem = new ProblemDetails
                        {
                            Status = StatusCodes.Status401Unauthorized,
                            Title = "Unauthorized",
                            Detail = reason,
                            Instance = ctx.HttpContext.Request.Path
                        };

                        ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        ctx.Response.ContentType = "application/problem+json";

                        await ctx.Response.WriteAsync(
                            JsonSerializer.Serialize(problem,
                                new JsonSerializerOptions
                                {
                                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                                }));
                    },

                    OnForbidden = async ctx =>
                    {
                        var role = ctx.HttpContext.User.FindFirst("role")?.Value ?? "unknown";

                        var problem = new ProblemDetails
                        {
                            Status = StatusCodes.Status403Forbidden,
                            Title = "Forbidden",
                            Detail = $"Your role '{role}' does not have permission to access " +
                                       $"this resource.",
                            Instance = ctx.HttpContext.Request.Path
                        };

                        ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
                        ctx.Response.ContentType = "application/problem+json";

                        await ctx.Response.WriteAsync(
                            JsonSerializer.Serialize(problem,
                                new JsonSerializerOptions
                                {
                                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                                }));
                    }
                };
            });

        services.AddAuthorizationBuilder()
            .AddPolicy("AdminOnly", p => p.RequireRole("admin"))
            .AddPolicy("CustomerOnly", p => p.RequireRole("customer"))
            .AddPolicy("Authenticated", p => p.RequireAuthenticatedUser());

        return services;
    }

    public static IServiceCollection AddOpenApiDocs(this IServiceCollection services)
    {
        services.AddOpenApi(options =>
        {
            options.AddDocumentTransformer((document, context, ct) =>
            {
                document.Info = new()
                {
                    Title = "B2B Marketplace API",
                    Version = "v1",
                    Description = "B2B marketplace — products, orders, JWT-secured endpoints."
                };
                return Task.CompletedTask;
            });

            options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
        });

        return services;
    }
}