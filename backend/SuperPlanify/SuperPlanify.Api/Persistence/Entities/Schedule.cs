using System.Text.Json;

namespace SuperPlanify.Api.Persistence.Entities;

public class Schedule
{
    public long Id { get; set; }

    public long OrganizationId { get; set; }
    public Organization Organization { get; set; } = null!;

    public required string Name { get; set; }
    public string? Description { get; set; }

    public JsonElement Settings { get; set; }
        = JsonSerializer.SerializeToElement(new { });

    public required DateTime CreatedAt { get; set; }
    public required DateTime UpdatedAt { get; set; }
    
    public ICollection<Event> Events { get; set; }
        = new List<Event>();
}