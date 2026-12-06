using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SuperPlanify.Api.Persistence.Entities;

namespace SuperPlanify.Api.Persistence.Configurations;

public class EventConfiguration
    : IEntityTypeConfiguration<Event>
{
    public void Configure(EntityTypeBuilder<Event> builder)
    {
        builder.ToTable("events", table =>
        {
            table.HasCheckConstraint(
                "ck_events_temporal_shape",
                """
                (
                    type = 'unique_event'
                    AND starts_at IS NOT NULL
                    AND ends_at IS NOT NULL
                    AND ends_at > starts_at
                    AND occurrence_starts_at_local IS NULL
                    AND occurrence_ends_at_local IS NULL
                    AND recurrence_timezone IS NULL
                    AND recurrence_rule IS NULL
                )
                OR
                (
                    type = 'recurring_event'
                    AND starts_at IS NULL
                    AND ends_at IS NULL
                    AND occurrence_starts_at_local IS NOT NULL
                    AND occurrence_ends_at_local IS NOT NULL
                    AND occurrence_ends_at_local > occurrence_starts_at_local
                    AND recurrence_timezone IS NOT NULL
                    AND btrim(recurrence_timezone) <> ''
                    AND recurrence_rule IS NOT NULL
                )
                """);
        });

        builder.HasKey(e => e.Id)
            .HasName("events_pkey");

        builder.Property(e => e.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(e => e.ScheduleId)
            .HasColumnName("schedule_id")
            .IsRequired();

        builder.Property(e => e.SourceActivityId)
            .HasColumnName("source_activity_id");

        builder.Property(e => e.Type)
            .HasColumnName("type")
            .HasColumnType("event_type")
            .IsRequired();

        builder.Property(e => e.Title)
            .HasColumnName("title")
            .HasColumnType("text")
            .IsRequired();

        builder.Property(e => e.Description)
            .HasColumnName("description");

        builder.Property(e => e.StartsAt)
            .HasColumnName("starts_at")
            .HasColumnType("timestamptz");

        builder.Property(e => e.EndsAt)
            .HasColumnName("ends_at")
            .HasColumnType("timestamptz");

        builder.Property(e => e.OccurrenceStartsAtLocal)
            .HasColumnName("occurrence_starts_at_local")
            .HasColumnType("timestamp without time zone");

        builder.Property(e => e.OccurrenceEndsAtLocal)
            .HasColumnName("occurrence_ends_at_local")
            .HasColumnType("timestamp without time zone");

        builder.Property(e => e.RecurrenceTimezone)
            .HasColumnName("recurrence_timezone")
            .HasColumnType("text");

        builder.Property(e => e.RecurrenceRule)
            .HasColumnName("recurrence_rule")
            .HasColumnType("jsonb");

        builder.Property(e => e.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("timestamptz")
            .IsRequired();

        builder.Property(e => e.UpdatedAt)
            .HasColumnName("updated_at")
            .HasColumnType("timestamptz")
            .IsRequired();

        builder.HasOne(e => e.Schedule)
            .WithMany(s => s.Events)
            .HasForeignKey(e => e.ScheduleId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName("events_schedule_id_fkey");

        builder.HasOne(e => e.SourceActivity)
            .WithMany()
            .HasForeignKey(e => e.SourceActivityId)
            .OnDelete(DeleteBehavior.SetNull)
            .HasConstraintName(
                "events_source_activity_id_fkey");

        builder.HasIndex(e => e.ScheduleId)
            .HasDatabaseName("ix_events_schedule_id");

        builder.HasIndex(e => new
            {
                e.ScheduleId,
                e.StartsAt
            })
            .HasDatabaseName(
                "ix_events_schedule_id_starts_at");

        builder.HasIndex(e => e.SourceActivityId)
            .HasDatabaseName(
                "ix_events_source_activity_id");
    }
}