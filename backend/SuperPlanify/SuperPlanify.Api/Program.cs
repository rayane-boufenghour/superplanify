using Microsoft.EntityFrameworkCore;
using SuperPlanify.Api.Persistence;
using SuperPlanify.Api.Persistence.Enums;
using Microsoft.AspNetCore.Authorization;
using SuperPlanify.Api.Authentication;
using SuperPlanify.Api.Integrations.Clerk;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("SuperPlanify") ??
                       throw new InvalidOperationException("Connection string 'SuperPlanify' is missing.");

builder.Services.AddDbContext<SuperPlanifyDbContext>(
    options => options.UseNpgsql(
        connectionString,
        npgsqlOptions =>
        {
            npgsqlOptions.MapEnum<OrganizationMembershipRole>(
                "organization_membership_role");

            npgsqlOptions.MapEnum<EventType>(
                "event_type");

            npgsqlOptions.MapEnum<EventExceptionType>(
                "event_exception_type");

            npgsqlOptions.MapEnum<CustomFieldOverrideOperation>(
                "custom_field_override_operation");

            npgsqlOptions.MapEnum<InvitationStatus>(
                "invitation_status");
        }));

builder.Services.AddClerkAuthentication(
    builder.Configuration);

builder.Services
    .AddAuthorizationBuilder()
    .SetFallbackPolicy(
        new AuthorizationPolicyBuilder()
            .RequireAuthenticatedUser()
            .Build());

builder.Services.AddSvixWebhookAuthentication(builder.Configuration);

builder.Services.AddScoped<ClerkUserSyncService>();

builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();