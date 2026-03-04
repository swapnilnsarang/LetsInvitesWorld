using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LetsInvitesWorld.Migrations
{
    /// <inheritdoc />
    public partial class addFontFamilyColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FontFamily",
                table: "Templates_Fields",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FontFamily",
                table: "Templates_Fields");
        }
    }
}
