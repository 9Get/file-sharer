using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FileSharer.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPublicSharingToFileMetadata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsPublic",
                table: "Files",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "PublicShareToken",
                table: "Files",
                type: "uuid",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsPublic",
                table: "Files");

            migrationBuilder.DropColumn(
                name: "PublicShareToken",
                table: "Files");
        }
    }
}
