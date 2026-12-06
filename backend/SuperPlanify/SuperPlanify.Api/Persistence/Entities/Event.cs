using System.Text.Json;
using SuperPlanify.Api.Persistence.Enums;

namespace SuperPlanify.Api.Persistence.Entities;

public class Event
{
    public long Id { get; set; }

    public long ScheduleId { get; set; }
    public Schedule Schedule { get; set; } = null!;

    public long? SourceActivityId { get; set; }
    public Activity? SourceActivity { get; set; }

    public required EventType Type { get; set; }

    public required string Title { get; set; }
    public string? Description { get; set; }

    public DateTime? StartsAt { get; set; }
    public DateTime? EndsAt { get; set; }

    public DateTime? OccurrenceStartsAtLocal { get; set; }
    public DateTime? OccurrenceEndsAtLocal { get; set; }
    public string? RecurrenceTimezone { get; set; }
    public JsonElement? RecurrenceRule { get; set; }

    public required DateTime CreatedAt { get; set; }
    public required DateTime UpdatedAt { get; set; }
    
    public ICollection<EventException> Exceptions { get; set; }
        = new List<EventException>();
    public ICollection<EventCustomFieldValue> CustomFieldValues { get; set; }
        = new List<EventCustomFieldValue>();
}