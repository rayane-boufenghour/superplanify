using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SuperPlanify.Api.Persistence.Entities;

namespace SuperPlanify.Api.Persistence.Configurations;

public class EventCustomFieldValueConfiguration
    : IEntityTypeConfiguration<EventCustomFieldValue>
{
    public void Configure(
        EntityTypeBuilder<EventCustomFieldValue> builder)
    {
        builder.ToTable("events_custom_field_values");

        builder.HasKey(v => new
            {
                v.EventId,
                v.CustomFieldId
            })
            .HasName("events_custom_field_values_pkey");

        builder.Property(v => v.EventId)
            .HasColumnName("event_id");

        builder.Property(v => v.CustomFieldId)
            .HasColumnName("custom_field_id");

        builder.Property(v => v.Value)
            .HasColumnName("value")
            .HasColumnType("jsonb")
            .IsRequired();

        builder.HasOne(v => v.Event)
            .WithMany(e => e.CustomFieldValues)
            .HasForeignKey(v => v.EventId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName(
                "events_custom_field_values_event_id_fkey");

        builder.HasOne(v => v.CustomField)
            .WithMany()
            .HasForeignKey(v => v.CustomFieldId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName(
                "events_custom_field_values_custom_field_id_fkey");
    }
}