namespace SuperPlanify.Api.Persistence.Entities;

public class Activity
{
    public long Id { get; set; }

    public long OrganizationId { get; set; }
    public Organization Organization { get; set; } = null!;

    public required string Title { get; set; }
    public string? Description { get; set; }

    public required DateTime CreatedAt { get; set; }
    public required DateTime UpdatedAt { get; set; }
    public ICollection<ActivityCustomFieldValue> CustomFieldValues { get; set; }
        = new List<ActivityCustomFieldValue>();
}