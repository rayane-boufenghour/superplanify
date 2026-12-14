using System.Text.Json.Serialization;

namespace SuperPlanify.Api.Integrations.Clerk;

public sealed class ClerkUserData
{
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonPropertyName("username")]
    public string? Username { get; init; }

    [JsonPropertyName("first_name")]
    public string? FirstName { get; init; }

    [JsonPropertyName("last_name")]
    public string? LastName { get; init; }

    [JsonPropertyName("primary_email_address_id")]
    public string? PrimaryEmailAddressId { get; init; }

    [JsonPropertyName("email_addresses")]
    public ClerkEmailAddressData[]? EmailAddresses { get; init; }
    
    [JsonPropertyName("updated_at")]
    public long? UpdatedAt { get; init; }
}

public sealed class ClerkEmailAddressData
{
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonPropertyName("email_address")]
    public string? EmailAddress { get; init; }

    [JsonPropertyName("verification")]
    public ClerkEmailVerificationData? Verification { get; init; }
}

public sealed class ClerkEmailVerificationData
{
    [JsonPropertyName("status")]
    public string? Status { get; init; }
}