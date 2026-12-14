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
        var email = GetVerifiedPrimaryEmail(data);
        var sourceUpdatedAt = data.UpdatedAt.GetValueOrDefault();

        if (email is null || sourceUpdatedAt <= 0)
        {
            return false;
        }

        var now = DateTime.UtcNow;

        var user = new User
        {
            AuthProviderId = data.Id,
            Email = email,
            AuthProviderUpdatedAtMs = sourceUpdatedAt,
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
    
    public async Task<bool> UpdateAsync(
        ClerkUserData data,
        CancellationToken cancellationToken)
    {
        var sourceUpdatedAt = data.UpdatedAt.GetValueOrDefault();

        if (string.IsNullOrWhiteSpace(data.Id) ||
            sourceUpdatedAt <= 0)
        {
            return false;
        }

        var email = GetVerifiedPrimaryEmail(data);

        if (email is null)
        {
            return false;
        }

        // Ensure the user exists, even if user.created
        // has not been delivered yet.
        if (!await CreateAsync(data, cancellationToken))
        {
            return false;
        }

        var now = DateTime.UtcNow;

        var affectedRows = await dbContext.Users
            .Where(user =>
                user.AuthProviderId == data.Id &&
                (user.AuthProviderUpdatedAtMs == null ||
                 user.AuthProviderUpdatedAtMs < sourceUpdatedAt))
            .ExecuteUpdateAsync(setters => setters
                    .SetProperty(user => user.Email, email)
                    .SetProperty(user => user.Username, data.Username)
                    .SetProperty(user => user.FirstName, data.FirstName)
                    .SetProperty(user => user.LastName, data.LastName)
                    .SetProperty(
                        user => user.AuthProviderUpdatedAtMs,
                        (long?)sourceUpdatedAt)
                    .SetProperty(user => user.UpdatedAt, now),
                cancellationToken);

        if (affectedRows == 0)
        {
            logger.LogInformation(
                "No newer Clerk profile to apply.");
        }
        else
        {
            logger.LogInformation(
                "Clerk user profile synchronized.");
        }

        return true;
    }
    
    private static string? GetVerifiedPrimaryEmail(
        ClerkUserData data)
    {
        if (string.IsNullOrWhiteSpace(data.PrimaryEmailAddressId))
        {
            return null;
        }

        var primaryEmail = data.EmailAddresses?
            .FirstOrDefault(email =>
                email?.Id == data.PrimaryEmailAddressId);

        if (primaryEmail is null ||
            string.IsNullOrWhiteSpace(primaryEmail.EmailAddress) ||
            primaryEmail.Verification?.Status != "verified")
        {
            return null;
        }

        return primaryEmail.EmailAddress
            .Trim()
            .ToLowerInvariant();
    }
}