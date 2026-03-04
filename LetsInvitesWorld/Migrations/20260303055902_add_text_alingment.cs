using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LetsInvitesWorld.Migrations
{
    /// <inheritdoc />
    public partial class add_text_alingment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TextAlign",
                table: "Templates_Fields",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "VerticalAlign",
                table: "Templates_Fields",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TextAlign",
                table: "Templates_Fields");

            migrationBuilder.DropColumn(
                name: "VerticalAlign",
                table: "Templates_Fields");
        }
    }
}
