using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LetsInvitesWorld.Migrations
{
    /// <inheritdoc />
    public partial class Update_Template_Filed_Table_add_columns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Templates_Fields_InviteTemplates_InviteTemplateId",
                table: "Templates_Fields");

            migrationBuilder.DropIndex(
                name: "IX_Templates_Fields_InviteTemplateId",
                table: "Templates_Fields");

            migrationBuilder.DropColumn(
                name: "InviteTemplateId",
                table: "Templates_Fields");

            migrationBuilder.AddColumn<string>(
                name: "FontColor",
                table: "Templates_Fields",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "FontSize",
                table: "Templates_Fields",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "Templates_Fields",
                type: "bit",
                nullable: false,
                defaultValue: false);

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
                name: "FontColor",
                table: "Templates_Fields");

            migrationBuilder.DropColumn(
                name: "FontSize",
                table: "Templates_Fields");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "Templates_Fields");

            migrationBuilder.AddColumn<Guid>(
                name: "InviteTemplateId",
                table: "Templates_Fields",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Templates_Fields_InviteTemplateId",
                table: "Templates_Fields",
                column: "InviteTemplateId");

            migrationBuilder.AddForeignKey(
                name: "FK_Templates_Fields_InviteTemplates_InviteTemplateId",
                table: "Templates_Fields",
                column: "InviteTemplateId",
                principalTable: "InviteTemplates",
                principalColumn: "Id");
        }
    }
}
