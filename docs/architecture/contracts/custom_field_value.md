# Custom Field Value

This contract defines the persisted JSON representation of custom-field values and occurrence-level overrides. The [general JSON conventions](README.md#general-conventions) apply. Values are interpreted and validated against their referenced [Custom Field Definition](custom_field_definition.md).

## 1. Values and exception overrides

Custom-field values are stored separately from definitions in `activities_custom_field_values.value` and `events_custom_field_values.value`, using the corresponding `custom_field_id`. Their JSON type must match the referenced definition. Absence of a value is represented by the absence of a value row, not by JSON `null`.

`event_exception_custom_field_overrides` uses relational `operation` and `value` columns:

| State | Meaning |
| --- | --- |
| No override row | Inherit the recurring event's value unchanged. |
| `operation = set` | Replace the inherited value with a valid JSON value. |
| `operation = remove` | Explicitly remove the inherited value; `value` must be SQL `NULL`. |

The application must enforce organization consistency, validate supplied values and assess the impact of definition changes that could invalidate existing values, including option removal and tighter constraints. The required-value policy must also be respected after overrides are applied.
