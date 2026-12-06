using SuperPlanify.Api.Persistence.Enums;

namespace SuperPlanify.Api.Persistence.Entities;

public class EventException
{
    public long Id { get; set; }

    public long EventId { get; set; }
    public Event Event { get; set; } = null!;

    public required DateTime OriginalOccurrenceLocal { get; set; }

    public required EventExceptionType Type { get; set; }

    public DateTime? ReplacementStartsAtLocal { get; set; }
    public DateTime? ReplacementEndsAtLocal { get; set; }

    public string? ReplacementTitle { get; set; }
    public string? ReplacementDescription { get; set; }

    public required DateTime CreatedAt { get; set; }
    public required DateTime UpdatedAt { get; set; }
    public ICollection<EventExceptionCustomFieldOverride> CustomFieldOverrides
    { get; set; } = new List<EventExceptionCustomFieldOverride>();
}