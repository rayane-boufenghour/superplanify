using System.Text.Json;

namespace SuperPlanify.Api.Persistence.Entities;

public class EventCustomFieldValue
{
    public long EventId { get; set; }
    public Event Event { get; set; } = null!;

    public long CustomFieldId { get; set; }
    public OrganizationCustomField CustomField { get; set; } = null!;

    public required JsonElement Value { get; set; }
}