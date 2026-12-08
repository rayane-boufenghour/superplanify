using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using SuperPlanify.Api.Persistence;
using SuperPlanify.Api.Persistence.Entities;
using Svix;
using Environment = System.Environment;

namespace SuperPlanify.Api.Integrations.Clerk;

public sealed class ClerkUserSyncService(
    SuperPlanifyDbContext dbContext,
    ILogger<ClerkUserSyncService> logger)
{
    public async Task<bool> CreateAsync(
        ClerkUserData data,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(data.Id))
        {
            return false;
        }

        // Check whether the user already exists.
        var exists = await dbContext.Users.AnyAsync(
            user => user.AuthProviderId == data.Id,
            cancellationToken);

        if (exists)
        {
            logger.LogInformation(
                "Clerk user already provisioned.");

            return true;
        }

        // Select the primary email address.
        if (string.IsNullOrWhiteSpace(data.PrimaryEmailAddressId))
        {
            return false;
        }

        var primaryEmail = data.EmailAddresses?
            .FirstOrDefault(email =>
                email?.Id == data.PrimaryEmailAddressId);

        if (primaryEmail is null ||
            string.IsNullOrWhiteSpace(primaryEmail.EmailAddress) ||
            primaryEmail.Verification?.Status != "verified")
        {
            return false;
        }

        var now = DateTime.UtcNow;

        var user = new User
        {
            AuthProviderId = data.Id,
            Email = primaryEmail.EmailAddress.Trim().ToLowerInvariant(),
            Username = data.Username,
            FirstName = data.FirstName,
            LastName = data.LastName,
            Preferences = JsonSerializer.SerializeToElement(new { }),
            CreatedAt = now,
            UpdatedAt = now,
            LastSeenAt = null
        };

        dbContext.Users.Add(user);

        try
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is PostgresException
            {
                SqlState: PostgresErrorCodes.UniqueViolation
            })
        {
            dbContext.Entry(user).State = EntityState.Detached;

            // Another request may have provisioned the same user.
            var alreadyProvisioned = await dbContext.Users.AnyAsync(
                existing => existing.AuthProviderId == data.Id,
                cancellationToken);

            if (!alreadyProvisioned)
            {
                throw;
            }

            return true;
        }

        logger.LogInformation(
            "Clerk user successfully provisioned.");

        return true;
    }
}