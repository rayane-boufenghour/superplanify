using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SuperPlanify.Api.Persistence.Entities;

namespace SuperPlanify.Api.Persistence.Configurations;

public class EventExceptionConfiguration
    : IEntityTypeConfiguration<EventException>
{
    public void Configure(
        EntityTypeBuilder<EventException> builder)
    {
        builder.ToTable("event_exceptions", table =>
        {
            table.HasCheckConstraint(
                "ck_event_exceptions_replacement_times",
                """
                (
                    type = 'cancelled'
                    AND replacement_starts_at_local IS NULL
                    AND replacement_ends_at_local IS NULL
                    AND replacement_title IS NULL
                    AND replacement_description IS NULL
                )
                OR
                (
                    type = 'modified'
                    AND (
                        (
                            replacement_starts_at_local IS NULL
                            AND replacement_ends_at_local IS NULL
                        )
                        OR
                        (
                            replacement_starts_at_local IS NOT NULL
                            AND replacement_ends_at_local IS NOT NULL
                            AND replacement_ends_at_local
                                > replacement_starts_at_local
                        )
                    )
                )
                """);
        });

        builder.HasKey(e => e.Id)
            .HasName("event_exceptions_pkey");

        builder.Property(e => e.Id)
            .HasColumnName("id")
            .UseIdentityByDefaultColumn();

        builder.Property(e => e.EventId)
            .HasColumnName("event_id")
            .IsRequired();

        builder.Property(e => e.OriginalOccurrenceLocal)
            .HasColumnName("original_occurrence_local")
            .HasColumnType("timestamp without time zone")
            .IsRequired();

        builder.Property(e => e.Type)
            .HasColumnName("type")
            .HasColumnType("event_exception_type")
            .IsRequired();

        builder.Property(e => e.ReplacementStartsAtLocal)
            .HasColumnName("replacement_starts_at_local")
            .HasColumnType("timestamp without time zone");

        builder.Property(e => e.ReplacementEndsAtLocal)
            .HasColumnName("replacement_ends_at_local")
            .HasColumnType("timestamp without time zone");

        builder.Property(e => e.ReplacementTitle)
            .HasColumnName("replacement_title")
            .HasColumnType("text");

        builder.Property(e => e.ReplacementDescription)
            .HasColumnName("replacement_description")
            .HasColumnType("text");

        builder.Property(e => e.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("timestamptz")
            .IsRequired();

        builder.Property(e => e.UpdatedAt)
            .HasColumnName("updated_at")
            .HasColumnType("timestamptz")
            .IsRequired();

        builder.HasOne(e => e.Event)
            .WithMany(e => e.Exceptions)
            .HasForeignKey(e => e.EventId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName(
                "event_exceptions_event_id_fkey");

        builder.HasIndex(e => new
            {
                e.EventId,
                e.OriginalOccurrenceLocal
            })
            .IsUnique()
            .HasDatabaseName(
                "uq_event_exceptions_event_occurrence");
    }
}