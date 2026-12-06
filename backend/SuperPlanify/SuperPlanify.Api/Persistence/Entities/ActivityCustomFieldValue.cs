using System.Text.Json;

namespace SuperPlanify.Api.Persistence.Entities;

public class ActivityCustomFieldValue
{
    public long ActivityId { get; set; }
    public Activity Activity { get; set; } = null!;

    public long CustomFieldId { get; set; }
    public OrganizationCustomField CustomField { get; set; } = null!;

    public required JsonElement Value { get; set; }
}