using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LetsInvitesWorld.Migrations
{
    /// <inheritdoc />
    public partial class add_columnin_User_invites_pdf : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InviteTemplates_Templates_Id",
                table: "InviteTemplates");

            migrationBuilder.DropTable(
                name: "User_Invites_Fields");

            migrationBuilder.AddColumn<string>(
                name: "GeneratedFileUrl",
                table: "User_Invites",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddForeignKey(
                name: "FK_InviteTemplates_Templates_Id",
                table: "InviteTemplates",
                column: "Id",
                principalTable: "Templates",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_InviteTemplates_Templates_Id",
                table: "InviteTemplates");

            migrationBuilder.DropColumn(
                name: "GeneratedFileUrl",
                table: "User_Invites");

            migrationBuilder.CreateTable(
                name: "User_Invites_Fields",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TemplateFieldId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserInviteId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FieldName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FontFamily = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User_Invites_Fields", x => x.Id);
                    table.ForeignKey(
                        name: "FK_User_Invites_Fields_Templates_Fields_TemplateFieldId",
                        column: x => x.TemplateFieldId,
                        principalTable: "Templates_Fields",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_User_Invites_Fields_User_Invites_UserInviteId",
                        column: x => x.UserInviteId,
                        principalTable: "User_Invites",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_User_Invites_Fields_TemplateFieldId",
                table: "User_Invites_Fields",
                column: "TemplateFieldId");

            migrationBuilder.CreateIndex(
                name: "IX_User_Invites_Fields_UserInviteId",
                table: "User_Invites_Fields",
                column: "UserInviteId");

            migrationBuilder.AddForeignKey(
                name: "FK_InviteTemplates_Templates_Id",
                table: "InviteTemplates",
                column: "Id",
                principalTable: "Templates",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
