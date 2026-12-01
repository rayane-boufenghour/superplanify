# Custom Field Definition

This contract defines the persisted JSONB format of `organization_custom_fields.definition`. The [general JSON conventions](README.md#general-conventions) apply. For stored values and exception overrides, see [Custom Field Value](custom_field_value.md).

## 1. Storage and identity

A custom field is an organization-level definition. Its name is not missing from the JSON: it is deliberately stored in the relational table.

| `organization_custom_fields` column | Meaning |
| --- | --- |
| `id` | Stable identity of the custom field. |
| `organization_id` | Organization that owns the definition. |
| `name` | User-facing field name, such as `Room` or `Teacher` (maximum 100 characters). |
| `definition` | JSONB object describing the field type and validation configuration. |

The schema enforces uniqueness of `(organization_id, name)`. Different organizations may use the same name independently. Renaming a field does not change its ID or the references to it. Do not duplicate `name`, `id` or `organization_id` inside `definition`.

## 2. Common definition properties

| Property | JSON type | Meaning |
| --- | --- | --- |
| `schema_version` | integer | Required; version of the definition contract, currently `1`. |
| `type` | string | Required; supported types specified below are `text`, `int` and `select`. |
| `required` | boolean | Required; whether a value is mandatory wherever the field's required-value policy applies. `false` allows absence, but does not allow invalid supplied values. |
| `constraints` | object | Optional type-specific validation constraints; allowed for `text` and `int`. |
| `options` | array of objects | Required for `select`; forbidden for `text` and `int`. |

The business-logic documentation must specify when required fields are enforced (for example, on events, templates and effective occurrence values after overrides). This contract does not introduce defaults or change that policy.

## 3. Text field

Example definition for a field named `Room`:

```json
{
  "schema_version": 1,
  "type": "text",
  "required": false,
  "constraints": { "max_length": 200 }
}
```

The value must be a JSON string. `max_length`, if supplied, must be a positive integer and limits the number of characters. Omitting it means no field-specific length limit. A numeric value is invalid even if it could be converted to text.

Example stored value: `"Room 204"`.

## 4. Integer field

Example definition for a field named `Capacity`:

```json
{
  "schema_version": 1,
  "type": "int",
  "required": false,
  "constraints": { "minimum": 0, "maximum": 5000 }
}
```

The value must be a JSON number representing an integer. `minimum` and `maximum` are optional integer bounds, both inclusive. If both are present, `minimum` must not exceed `maximum`. Omission means there is no corresponding field-specific bound.

Example stored value: `120`. The string `"120"` and fractional values are invalid.

## 5. Selection field

Example definition for a field named `Session type`:

```json
{
  "schema_version": 1,
  "type": "select",
  "required": true,
  "options": [
    { "id": "lecture", "label": "Lecture" },
    { "id": "exam", "label": "Exam" }
  ]
}
```

A selection field accepts exactly one option. `options` must be a non-empty array. Each option has a non-empty string `id` (unique within the field) and a non-empty string `label` (user-facing text). Option IDs must remain stable when labels change.

The stored value is the selected option ID as a JSON string, for example `"lecture"`, not the display label or an option object. Values referring to nonexistent options must be rejected. Multi-selection is outside this contract.

The earlier database conventions illustrate boolean and date JSON values, but do not define corresponding type identifiers or validation contracts. These types must not be treated as supported by this document until their contracts are specified.
