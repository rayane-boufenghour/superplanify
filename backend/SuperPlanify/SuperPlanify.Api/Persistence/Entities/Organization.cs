using System.Text.Json;

namespace SuperPlanify.Api.Persistence.Entities;

public class Organization
{
    public long Id { get; set; }

    public required string Name { get; set; }
    public string? Description { get; set; }

    public long CreatedByUserId { get; set; }
    public User CreatedByUser { get; set; } = null!;

    public JsonElement Settings { get; set; }
        = JsonSerializer.SerializeToElement(new { });

    public required DateTime CreatedAt { get; set; }
    public required DateTime UpdatedAt { get; set; }

    public ICollection<OrganizationMembership> Memberships { get; set; }
        = new List<OrganizationMembership>();
    
    public ICollection<Schedule> Schedules { get; set; }
        = new List<Schedule>();
    
    public ICollection<Activity> Activities { get; set; }
        = new List<Activity>();
    public ICollection<OrganizationCustomField> CustomFields { get; set; }
        = new List<OrganizationCustomField>();
    public ICollection<Invitation> Invitations { get; set; }
        = new List<Invitation>();
}