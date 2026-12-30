using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SecurityFootage.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddEntraIdentityToUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "EntraObjectId",
                table: "Users",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "EntraTenantId",
                table: "Users",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_EntraObjectId_EntraTenantId",
                table: "Users",
                columns: new[] { "EntraObjectId", "EntraTenantId" },
                unique: true,
                filter: "[EntraObjectId] IS NOT NULL AND [EntraTenantId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Users_EntraObjectId_EntraTenantId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "EntraObjectId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "EntraTenantId",
                table: "Users");
        }
    }
}
