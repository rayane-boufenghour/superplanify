using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;

namespace SuperPlanify.Api.Authentication;

public static class AuthenticationExtensions
{
    public static IServiceCollection AddClerkAuthentication(
        this IServiceCollection services,
        IConfiguration configuration,
        IWebHostEnvironment environment)
    {
        var clerkIssuer = configuration["Clerk:Issuer"]
                          ?? throw new InvalidOperationException(
                              "Clerk issuer is missing.");

        var authorizedParties = configuration
                                    .GetSection("Clerk:AuthorizedParties")
                                    .Get<string[]>()
                                ?? throw new InvalidOperationException(
                                    "Clerk authorized parties are missing.");

        if (authorizedParties.Length == 0)
        {
            throw new InvalidOperationException(
                "Clerk authorized parties cannot be empty.");
        }

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.Authority = clerkIssuer;
                options.RequireHttpsMetadata = true;
                options.MapInboundClaims = false;
                options.IncludeErrorDetails = environment.IsDevelopment();

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = clerkIssuer,

                    ValidateAudience = false,

                    ValidateIssuerSigningKey = true,
                    RequireSignedTokens = true,
                    ValidAlgorithms = [SecurityAlgorithms.RsaSha256],
                    ValidTypes = ["JWT"],

                    ValidateLifetime = true,
                    RequireExpirationTime = true,
                    ClockSkew = TimeSpan.FromSeconds(5)
                };

                options.Events = new JwtBearerEvents
                {
                    OnTokenValidated = context =>
                    {
                        var principal = context.Principal;

                        var authorizedParty = principal?
                            .FindFirst("azp")?.Value;

                        var subject = principal?
                            .FindFirst("sub")?.Value;

                        var sessionId = principal?
                            .FindFirst("sid")?.Value;

                        if (authorizedParty is null ||
                            !authorizedParties.Contains(
                                authorizedParty, StringComparer.Ordinal))
                        {
                            context.Fail("Invalid authorized party.");
                        }
                        else if (string.IsNullOrWhiteSpace(subject) ||
                                 string.IsNullOrWhiteSpace(sessionId))
                        {
                            context.Fail("Missing session identity.");
                        }

                        return Task.CompletedTask;
                    }
                };
            });

        return services;
    }

    public static IServiceCollection AddSvixWebhookAuthentication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var webhookSigningSecret =
            configuration["Clerk:WebhookSigningSecret"];

        if (string.IsNullOrWhiteSpace(webhookSigningSecret))
        {
            throw new InvalidOperationException(
                "Clerk webhook signing secret is missing.");
        }

        services.AddSingleton(
            new Svix.Webhook(webhookSigningSecret));

        return services;
    }
}