using System.Text.Json;
using SuperPlanify.Api.Persistence.Enums;

namespace SuperPlanify.Api.Persistence.Entities;

public class EventExceptionCustomFieldOverride
{
    public long EventExceptionId { get; set; }
    public EventException EventException { get; set; } = null!;

    public long CustomFieldId { get; set; }
    public OrganizationCustomField CustomField { get; set; } = null!;

    public required CustomFieldOverrideOperation Operation { get; set; }

    public JsonElement? Value { get; set; }
}