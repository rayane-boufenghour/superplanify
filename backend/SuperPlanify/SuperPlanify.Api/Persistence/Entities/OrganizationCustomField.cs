using System.Text.Json;

namespace SuperPlanify.Api.Persistence.Entities;

public class OrganizationCustomField
{
    public long Id { get; set; }

    public long OrganizationId { get; set; }
    public Organization Organization { get; set; } = null!;

    public required string Name { get; set; }

    public required JsonElement Definition { get; set; }
}