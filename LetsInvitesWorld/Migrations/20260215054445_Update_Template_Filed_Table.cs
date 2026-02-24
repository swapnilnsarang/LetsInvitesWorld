using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LetsInvitesWorld.Migrations
{
    /// <inheritdoc />
    public partial class Update_Template_Filed_Table : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Height",
                table: "Templates_Fields",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "InviteTemplateId",
                table: "Templates_Fields",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PosX",
                table: "Templates_Fields",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PosY",
                table: "Templates_Fields",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Width",
                table: "Templates_Fields",
                type: "int",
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Templates_Fields_InviteTemplates_InviteTemplateId",
                table: "Templates_Fields");

            migrationBuilder.DropIndex(
                name: "IX_Templates_Fields_InviteTemplateId",
                table: "Templates_Fields");

            migrationBuilder.DropColumn(
                name: "Height",
                table: "Templates_Fields");

            migrationBuilder.DropColumn(
                name: "InviteTemplateId",
                table: "Templates_Fields");

            migrationBuilder.DropColumn(
                name: "PosX",
                table: "Templates_Fields");

            migrationBuilder.DropColumn(
                name: "PosY",
                table: "Templates_Fields");

            migrationBuilder.DropColumn(
                name: "Width",
                table: "Templates_Fields");
        }
    }
}
