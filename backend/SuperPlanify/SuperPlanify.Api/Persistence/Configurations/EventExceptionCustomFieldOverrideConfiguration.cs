using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SuperPlanify.Api.Persistence.Entities;

namespace SuperPlanify.Api.Persistence.Configurations;

public class EventExceptionCustomFieldOverrideConfiguration
    : IEntityTypeConfiguration<EventExceptionCustomFieldOverride>
{
    public void Configure(
        EntityTypeBuilder<EventExceptionCustomFieldOverride> builder)
    {
        builder.ToTable("event_exception_custom_field_overrides", table =>
        {
            table.HasCheckConstraint(
                "ck_event_exception_custom_field_override_value",
                """
                (operation = 'set' AND value IS NOT NULL)
                OR
                (operation = 'remove' AND value IS NULL)
                """);
        });

        builder.HasKey(v => new
            {
                v.EventExceptionId,
                v.CustomFieldId
            })
            .HasName("event_exception_custom_field_overrides_pkey");

        builder.Property(v => v.EventExceptionId)
            .HasColumnName("event_exception_id");

        builder.Property(v => v.CustomFieldId)
            .HasColumnName("custom_field_id");

        builder.Property(v => v.Operation)
            .HasColumnName("operation")
            .HasColumnType("custom_field_override_operation")
            .IsRequired();

        builder.Property(v => v.Value)
            .HasColumnName("value")
            .HasColumnType("jsonb");

        builder.HasOne(v => v.EventException)
            .WithMany(e => e.CustomFieldOverrides)
            .HasForeignKey(v => v.EventExceptionId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName(
                "event_exception_custom_field_overrides_event_exception_id_fkey");

        builder.HasOne(v => v.CustomField)
            .WithMany()
            .HasForeignKey(v => v.CustomFieldId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName(
                "event_exception_custom_field_overrides_custom_field_id_fkey");
    }
}