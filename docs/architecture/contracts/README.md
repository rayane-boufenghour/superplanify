# JSON Contracts

This directory defines the JSONB contracts used by SuperPlanify V1. It describes the persisted data format, not the HTTP API contract or the complete business logic.

## Contracts

| Contract | Responsibility |
| --- | --- |
| [Recurrence rule](recurrence_rule.md) | Recurrence patterns, termination conditions and validation. |
| [Custom field definition](custom_field_definition.md) | Organization-level field identity, supported types and validation configuration. |
| [Custom field value](custom_field_value.md) | Stored values, absence and occurrence-level overrides. |

## General conventions

The following conventions apply to all contracts in this directory.

- JSON property names and technical enum values use `snake_case` and are case-sensitive.
- Recurrence rules and custom-field definitions are JSON objects with a required integer `schema_version`.
- Version 1 (`schema_version: 1`) is the only supported version described here.
- Unknown versions, unknown properties, unsupported combinations, incorrect JSON types and missing required properties must be rejected. Optional properties must be omitted rather than set to JSON `null`.
- JSON numbers representing integers must have an integer value. Numeric strings are not accepted as numbers.
- Dates use the ISO `YYYY-MM-DD` format and must represent valid calendar dates.
- Custom-field values are typed JSON values, not versioned objects: their interpretation depends on their referenced definition.
