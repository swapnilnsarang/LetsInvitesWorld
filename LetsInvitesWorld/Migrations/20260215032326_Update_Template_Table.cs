using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LetsInvitesWorld.Migrations
{
    /// <inheritdoc />
    public partial class Update_Template_Table : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MediaType",
                table: "Templates",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MediaUrl",
                table: "Templates",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MediaType",
                table: "Templates");

            migrationBuilder.DropColumn(
                name: "MediaUrl",
                table: "Templates");
        }
    }
}
