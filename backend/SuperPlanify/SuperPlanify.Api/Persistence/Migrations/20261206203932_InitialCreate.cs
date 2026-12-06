using System;
using System.Text.Json;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;
using SuperPlanify.Api.Persistence.Enums;

#nullable disable

namespace SuperPlanify.Api.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:Enum:custom_field_override_operation", "remove,set")
                .Annotation("Npgsql:Enum:event_exception_type", "cancelled,modified")
                .Annotation("Npgsql:Enum:event_type", "recurring_event,unique_event")
                .Annotation("Npgsql:Enum:invitation_status", "declined,pending")
                .Annotation("Npgsql:Enum:organization_membership_role", "admin,member");

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    auth_provider_id = table.Column<string>(type: "text", nullable: false),
                    email = table.Column<string>(type: "text", nullable: false),
                    first_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    last_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    username = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    preferences = table.Column<JsonElement>(type: "jsonb", nullable: false, defaultValueSql: "'{}'::jsonb"),
                    created_at = table.Column<DateTime>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamptz", nullable: false),
                    last_seen_at = table.Column<DateTime>(type: "timestamptz", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("users_pkey", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "organizations",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    created_by_user_id = table.Column<long>(type: "bigint", nullable: false),
                    settings = table.Column<JsonElement>(type: "jsonb", nullable: false, defaultValueSql: "'{}'::jsonb"),
                    created_at = table.Column<DateTime>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("organizations_pkey", x => x.id);
                    table.ForeignKey(
                        name: "organizations_created_by_user_id_fkey",
                        column: x => x.created_by_user_id,
                        principalTable: "users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "activities",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    organization_id = table.Column<long>(type: "bigint", nullable: false),
                    title = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("activities_pkey", x => x.id);
                    table.ForeignKey(
                        name: "activities_organization_id_fkey",
                        column: x => x.organization_id,
                        principalTable: "organizations",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "invitations",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    inviter_id = table.Column<long>(type: "bigint", nullable: false),
                    invited_email = table.Column<string>(type: "text", nullable: false),
                    organization_id = table.Column<long>(type: "bigint", nullable: false),
                    status = table.Column<InvitationStatus>(type: "invitation_status", nullable: false, defaultValue: InvitationStatus.Pending),
                    created_at = table.Column<DateTime>(type: "timestamptz", nullable: false),
                    declined_at = table.Column<DateTime>(type: "timestamptz", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("invitations_pkey", x => x.id);
                    table.ForeignKey(
                        name: "invitations_inviter_id_fkey",
                        column: x => x.inviter_id,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "invitations_organization_id_fkey",
                        column: x => x.organization_id,
                        principalTable: "organizations",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "organization_custom_fields",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    organization_id = table.Column<long>(type: "bigint", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    definition = table.Column<JsonElement>(type: "jsonb", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("organization_custom_fields_pkey", x => x.id);
                    table.ForeignKey(
                        name: "organization_custom_fields_organization_id_fkey",
                        column: x => x.organization_id,
                        principalTable: "organizations",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "organization_memberships",
                columns: table => new
                {
                    organization_id = table.Column<long>(type: "bigint", nullable: false),
                    user_id = table.Column<long>(type: "bigint", nullable: false),
                    role = table.Column<OrganizationMembershipRole>(type: "organization_membership_role", nullable: false, defaultValue: OrganizationMembershipRole.Member),
                    created_at = table.Column<DateTime>(type: "timestamptz", nullable: false),
                    invited_by_user_id = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("organization_memberships_pkey", x => new { x.organization_id, x.user_id });
                    table.ForeignKey(
                        name: "organization_memberships_invited_by_user_id_fkey",
                        column: x => x.invited_by_user_id,
                        principalTable: "users",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "organization_memberships_organization_id_fkey",
                        column: x => x.organization_id,
                        principalTable: "organizations",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "organization_memberships_user_id_fkey",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "schedules",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    organization_id = table.Column<long>(type: "bigint", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    settings = table.Column<JsonElement>(type: "jsonb", nullable: false, defaultValueSql: "'{}'::jsonb"),
                    created_at = table.Column<DateTime>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("schedules_pkey", x => x.id);
                    table.ForeignKey(
                        name: "schedules_organization_id_fkey",
                        column: x => x.organization_id,
                        principalTable: "organizations",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "activities_custom_field_values",
                columns: table => new
                {
                    activity_id = table.Column<long>(type: "bigint", nullable: false),
                    custom_field_id = table.Column<long>(type: "bigint", nullable: false),
                    value = table.Column<JsonElement>(type: "jsonb", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("activities_custom_field_values_pkey", x => new { x.activity_id, x.custom_field_id });
                    table.ForeignKey(
                        name: "activities_custom_field_values_activity_id_fkey",
                        column: x => x.activity_id,
                        principalTable: "activities",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "activities_custom_field_values_custom_field_id_fkey",
                        column: x => x.custom_field_id,
                        principalTable: "organization_custom_fields",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "events",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    schedule_id = table.Column<long>(type: "bigint", nullable: false),
                    source_activity_id = table.Column<long>(type: "bigint", nullable: true),
                    type = table.Column<EventType>(type: "event_type", nullable: false),
                    title = table.Column<string>(type: "text", nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    starts_at = table.Column<DateTime>(type: "timestamptz", nullable: true),
                    ends_at = table.Column<DateTime>(type: "timestamptz", nullable: true),
                    occurrence_starts_at_local = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    occurrence_ends_at_local = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    recurrence_timezone = table.Column<string>(type: "text", nullable: true),
                    recurrence_rule = table.Column<JsonElement>(type: "jsonb", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("events_pkey", x => x.id);
                    table.CheckConstraint("ck_events_temporal_shape", "(\r\n    type = 'unique_event'\r\n    AND starts_at IS NOT NULL\r\n    AND ends_at IS NOT NULL\r\n    AND ends_at > starts_at\r\n    AND occurrence_starts_at_local IS NULL\r\n    AND occurrence_ends_at_local IS NULL\r\n    AND recurrence_timezone IS NULL\r\n    AND recurrence_rule IS NULL\r\n)\r\nOR\r\n(\r\n    type = 'recurring_event'\r\n    AND starts_at IS NULL\r\n    AND ends_at IS NULL\r\n    AND occurrence_starts_at_local IS NOT NULL\r\n    AND occurrence_ends_at_local IS NOT NULL\r\n    AND occurrence_ends_at_local > occurrence_starts_at_local\r\n    AND recurrence_timezone IS NOT NULL\r\n    AND btrim(recurrence_timezone) <> ''\r\n    AND recurrence_rule IS NOT NULL\r\n)");
                    table.ForeignKey(
                        name: "events_schedule_id_fkey",
                        column: x => x.schedule_id,
                        principalTable: "schedules",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "events_source_activity_id_fkey",
                        column: x => x.source_activity_id,
                        principalTable: "activities",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "event_exceptions",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    event_id = table.Column<long>(type: "bigint", nullable: false),
                    original_occurrence_local = table.Column<DateTime>(type: "timestamp without time zone", nullable: false),
                    type = table.Column<EventExceptionType>(type: "event_exception_type", nullable: false),
                    replacement_starts_at_local = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    replacement_ends_at_local = table.Column<DateTime>(type: "timestamp without time zone", nullable: true),
                    replacement_title = table.Column<string>(type: "text", nullable: true),
                    replacement_description = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamptz", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamptz", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("event_exceptions_pkey", x => x.id);
                    table.CheckConstraint("ck_event_exceptions_replacement_times", "(\r\n    type = 'cancelled'\r\n    AND replacement_starts_at_local IS NULL\r\n    AND replacement_ends_at_local IS NULL\r\n    AND replacement_title IS NULL\r\n    AND replacement_description IS NULL\r\n)\r\nOR\r\n(\r\n    type = 'modified'\r\n    AND (\r\n        (\r\n            replacement_starts_at_local IS NULL\r\n            AND replacement_ends_at_local IS NULL\r\n        )\r\n        OR\r\n        (\r\n            replacement_starts_at_local IS NOT NULL\r\n            AND replacement_ends_at_local IS NOT NULL\r\n            AND replacement_ends_at_local\r\n                > replacement_starts_at_local\r\n        )\r\n    )\r\n)");
                    table.ForeignKey(
                        name: "event_exceptions_event_id_fkey",
                        column: x => x.event_id,
                        principalTable: "events",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "events_custom_field_values",
                columns: table => new
                {
                    event_id = table.Column<long>(type: "bigint", nullable: false),
                    custom_field_id = table.Column<long>(type: "bigint", nullable: false),
                    value = table.Column<JsonElement>(type: "jsonb", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("events_custom_field_values_pkey", x => new { x.event_id, x.custom_field_id });
                    table.ForeignKey(
                        name: "events_custom_field_values_custom_field_id_fkey",
                        column: x => x.custom_field_id,
                        principalTable: "organization_custom_fields",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "events_custom_field_values_event_id_fkey",
                        column: x => x.event_id,
                        principalTable: "events",
                        principalColumn: "id");
                });

            migrationBuilder.CreateTable(
                name: "event_exception_custom_field_overrides",
                columns: table => new
                {
                    event_exception_id = table.Column<long>(type: "bigint", nullable: false),
                    custom_field_id = table.Column<long>(type: "bigint", nullable: false),
                    operation = table.Column<CustomFieldOverrideOperation>(type: "custom_field_override_operation", nullable: false),
                    value = table.Column<JsonElement>(type: "jsonb", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("event_exception_custom_field_overrides_pkey", x => new { x.event_exception_id, x.custom_field_id });
                    table.CheckConstraint("ck_event_exception_custom_field_override_value", "(operation = 'set' AND value IS NOT NULL)\r\nOR\r\n(operation = 'remove' AND value IS NULL)");
                    table.ForeignKey(
                        name: "event_exception_custom_field_overrides_custom_field_id_fkey",
                        column: x => x.custom_field_id,
                        principalTable: "organization_custom_fields",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "event_exception_custom_field_overrides_event_exception_id_fkey",
                        column: x => x.event_exception_id,
                        principalTable: "event_exceptions",
                        principalColumn: "id");
                });

            migrationBuilder.CreateIndex(
                name: "ix_activities_organization_id",
                table: "activities",
                column: "organization_id");

            migrationBuilder.CreateIndex(
                name: "uq_event_exceptions_event_occurrence",
                table: "event_exceptions",
                columns: new[] { "event_id", "original_occurrence_local" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_events_schedule_id",
                table: "events",
                column: "schedule_id");

            migrationBuilder.CreateIndex(
                name: "ix_events_schedule_id_starts_at",
                table: "events",
                columns: new[] { "schedule_id", "starts_at" });

            migrationBuilder.CreateIndex(
                name: "ix_events_source_activity_id",
                table: "events",
                column: "source_activity_id");

            migrationBuilder.CreateIndex(
                name: "uq_invitations_organization_email",
                table: "invitations",
                columns: new[] { "organization_id", "invited_email" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "uq_organization_custom_fields_organization_name",
                table: "organization_custom_fields",
                columns: new[] { "organization_id", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_organization_memberships_user_id",
                table: "organization_memberships",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_schedules_organization_id",
                table: "schedules",
                column: "organization_id");

            migrationBuilder.CreateIndex(
                name: "ux_users_auth_provider_id",
                table: "users",
                column: "auth_provider_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_users_email",
                table: "users",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_users_username",
                table: "users",
                column: "username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "activities_custom_field_values");

            migrationBuilder.DropTable(
                name: "event_exception_custom_field_overrides");

            migrationBuilder.DropTable(
                name: "events_custom_field_values");

            migrationBuilder.DropTable(
                name: "invitations");

            migrationBuilder.DropTable(
                name: "organization_memberships");

            migrationBuilder.DropTable(
                name: "event_exceptions");

            migrationBuilder.DropTable(
                name: "organization_custom_fields");

            migrationBuilder.DropTable(
                name: "events");

            migrationBuilder.DropTable(
                name: "schedules");

            migrationBuilder.DropTable(
                name: "activities");

            migrationBuilder.DropTable(
                name: "organizations");

            migrationBuilder.DropTable(
                name: "users");
        }
    }
}
