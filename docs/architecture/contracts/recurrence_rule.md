# Recurrence Rule

This contract defines the persisted JSONB format of `events.recurrence_rule`. The [general JSON conventions](README.md#general-conventions) apply.

## 1. Storage and responsibility

`events.recurrence_rule` defines the recurrence pattern and its termination condition. It does not contain the event's title, timezone, occurrence timestamps or exceptions.

A recurring event stores the following information in dedicated relational columns:

| Column | Meaning |
| --- | --- |
| `occurrence_starts_at_local` | Local start datetime of the first theoretical occurrence; the recurrence anchor. |
| `occurrence_ends_at_local` | Local end datetime of that same first occurrence. |
| `recurrence_timezone` | IANA timezone used to interpret and generate local occurrences. |
| `recurrence_rule` | JSONB object defining how occurrences repeat and when the series ends. |

For example:

```text
occurrence_starts_at_local = 2027-01-04 09:00:00
occurrence_ends_at_local   = 2027-01-04 11:00:00
recurrence_timezone       = Europe/Paris
```

```json
{
  "schema_version": 1,
  "frequency": "weekly",
  "interval": 2,
  "weekdays": ["monday"],
  "ends": {
    "type": "until",
    "date": "2027-12-31"
  }
}
```

This series generates an occurrence every other Monday, from 09:00 to 11:00 in Paris local time, beginning on January 4, 2027. Its last occurrence starts on December 20, 2027.

The local end datetime is **not the end of the series**. It defines the end of the first occurrence. The series boundary is defined exclusively by `ends`.

The local offset between the two occurrence timestamps is preserved for subsequent occurrences. This supports overnight and multi-day events. Occurrences are generated in the series timezone before their start and end are converted to UTC. The policy for ambiguous or nonexistent local times during daylight-saving transitions must be defined in the recurrence business-logic documentation before implementation.

For a unique event, `recurrence_rule` and the other recurrence-specific columns must be SQL `NULL`.

## 2. Root properties

| Property | JSON type | Required | Meaning |
| --- | --- | --- | --- |
| `schema_version` | integer | Always | Version of the persisted JSON contract. Must be `1`. |
| `frequency` | string | Always | Calendar unit used to repeat the pattern: `daily`, `weekly` or `monthly`. |
| `interval` | integer | Always | Number of frequency units between active days, weeks or months. Must be greater than or equal to 1. |
| `weekdays` | array of strings | Weekly only | Weekdays on which an occurrence is generated during an active week. Forbidden for daily and monthly rules. |
| `ends` | object | Always | Termination condition of the series. |

`interval` is not an occurrence count. For example, `frequency: "weekly"` with `interval: 2` activates every second calendar week, regardless of how many weekdays are selected.

## 3. Daily recurrence

An occurrence is generated every `interval` calendar days, beginning on the anchor date, at the same local start time.

```json
{
  "schema_version": 1,
  "frequency": "daily",
  "interval": 2,
  "ends": { "type": "count", "count": 4 }
}
```

With an anchor of January 4, 2027 at 09:00, the occurrences start on January 4, 6, 8 and 10 at 09:00 local time. An interval of 1 means every day. `weekdays` is forbidden; a weekday-only pattern must use weekly recurrence instead.

## 4. Weekly recurrence

`weekdays` must contain one to seven distinct values from:

```text
monday, tuesday, wednesday, thursday, friday, saturday, sunday
```

Calendar weeks start on Monday. The week containing the anchor is the first active week. An occurrence is generated on each selected weekday of every `interval`-th week. No occurrence may start before the anchor, and the anchor weekday must be selected. Array order does not affect the rule.

```json
{
  "schema_version": 1,
  "frequency": "weekly",
  "interval": 2,
  "weekdays": ["monday", "wednesday", "friday"],
  "ends": { "type": "never" }
}
```

With an anchor on Wednesday, January 6, 2027, the first occurrences start on January 6, 8, 18, 20 and 22. January 4 is excluded because it precedes the anchor; January 11–17 is an inactive week.

An interval of 1 means every week. Selecting all seven weekdays with interval 1 is equivalent to daily recurrence with interval 1.

## 5. Monthly recurrence

V1 supports recurrence on a fixed day of the month, derived from the anchor's local calendar date. No additional day-of-month property is stored.

```json
{
  "schema_version": 1,
  "frequency": "monthly",
  "interval": 1,
  "ends": { "type": "count", "count": 4 }
}
```

With an anchor on January 31, 2027, occurrences start on January 31, March 31, May 31 and July 31. Months that do not contain the anchor's day are skipped, not clamped to their last day. A skipped month does not count as an occurrence and does not change the interval phase. An interval of 2 activates every second month relative to the anchor month.

`weekdays` is forbidden. Patterns such as the first Monday, the last Friday or the last day of every month are not supported in V1.

## 6. Series termination: `ends`

`ends` is a discriminated object: its `type` determines exactly which other property is permitted.

| `ends.type` | Additional required property | Meaning |
| --- | --- | --- |
| `never` | None | No predefined termination date. |
| `until` | `date` (string) | Inclusive last eligible local occurrence start date. |
| `count` | `count` (positive integer) | Maximum number of theoretical occurrences, including the anchor. |

**No predefined end**

```json
{ "type": "never" }
```

The series is unbounded, but occurrence generation must always be restricted to a finite requested window.

**End by date**

```json
{ "type": "until", "date": "2027-12-31" }
```

An occurrence is eligible if its theoretical local start date is on or before December 31, 2027. Its end may fall after that date. The date is interpreted in `recurrence_timezone`, not UTC, and must not precede the anchor date. The boundary does not have to match an actual occurrence date.

**End after a number of occurrences**

```json
{ "type": "count", "count": 10 }
```

Generate exactly ten theoretical occurrences over the lifetime of the series, including the anchor. For a weekly rule with multiple weekdays, each generated occurrence counts individually, not each week. Cancelled or moved occurrences still count toward the original series limit; exceptions do not generate additional theoretical occurrences.

`date` and `count` must never be supplied together. Neither is allowed when `type` is `never`.

## 7. Validation summary

| Property | Daily | Weekly | Monthly |
| --- | --- | --- | --- |
| `schema_version` | Required | Required | Required |
| `frequency` | Required | Required | Required |
| `interval` | Required | Required | Required |
| `weekdays` | Forbidden | Required | Forbidden |
| `ends` | Required | Required | Required |

Reject, for example, an interval of zero, an empty or duplicate weekday list, a weekly anchor outside the selected weekdays, an invalid calendar date, an unsupported frequency, or an end condition carrying irrelevant properties. V1 does not support yearly recurrence, multiple patterns in one rule, or embedded exception rules.

## 8. Relationship with exceptions and series splits

A recurrence rule generates theoretical occurrences. Exceptions are separate rows in `event_exceptions`; `original_occurrence_local` identifies the theoretical local start datetime of the targeted occurrence, even if it is moved.

- A change to one occurrence uses an exception, not a new recurrence rule.
- A change from a selected occurrence onward uses a series split.
- A change restricted to an internal range may split the series into three segments: unchanged before, modified within, unchanged after.

Series changes require impact analysis for existing exceptions. Incompatible exceptions must not be silently deleted or migrated. Past occurrences must not be retroactively rewritten. Splits must preserve the occurrence set outside the changed range, including the original interval phase and remaining count where applicable. Detailed split and exception-resolution algorithms belong to the recurrence business-logic documentation.
