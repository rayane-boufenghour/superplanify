using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SuperPlanify.Api.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAuthProviderUpdatedAt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "auth_provider_updated_at_ms",
                table: "users",
                type: "bigint",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "auth_provider_updated_at_ms",
                table: "users");
        }
    }
}
