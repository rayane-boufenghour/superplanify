using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SuperPlanify.Api.Persistence.Entities;

namespace SuperPlanify.Api.Persistence.Configurations;

public class ActivityCustomFieldValueConfiguration
    : IEntityTypeConfiguration<ActivityCustomFieldValue>
{
    public void Configure(
        EntityTypeBuilder<ActivityCustomFieldValue> builder)
    {
        builder.ToTable("activities_custom_field_values");

        builder.HasKey(v => new
            {
                v.ActivityId,
                v.CustomFieldId
            })
            .HasName("activities_custom_field_values_pkey");

        builder.Property(v => v.ActivityId)
            .HasColumnName("activity_id");

        builder.Property(v => v.CustomFieldId)
            .HasColumnName("custom_field_id");

        builder.Property(v => v.Value)
            .HasColumnName("value")
            .HasColumnType("jsonb")
            .IsRequired();

        builder.HasOne(v => v.Activity)
            .WithMany(a => a.CustomFieldValues)
            .HasForeignKey(v => v.ActivityId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName(
                "activities_custom_field_values_activity_id_fkey");

        builder.HasOne(v => v.CustomField)
            .WithMany()
            .HasForeignKey(v => v.CustomFieldId)
            .OnDelete(DeleteBehavior.NoAction)
            .HasConstraintName(
                "activities_custom_field_values_custom_field_id_fkey");
    }
}