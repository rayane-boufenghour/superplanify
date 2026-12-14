using System.Text.Json;

namespace SuperPlanify.Api.Persistence.Entities;

public class User
{
    public long Id { get; set; }

    public required string AuthProviderId { get; set; }
    public required string Email { get; set; }

    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Username { get; set; }

    public JsonElement Preferences { get; set; }
        = JsonSerializer.SerializeToElement(new { });

    public required DateTime CreatedAt { get; set; }
    public required DateTime UpdatedAt { get; set; }
    public long? AuthProviderUpdatedAtMs { get; set; }
    public DateTime? LastSeenAt { get; set; }
}