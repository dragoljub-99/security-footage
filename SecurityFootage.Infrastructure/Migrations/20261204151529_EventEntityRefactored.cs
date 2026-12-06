using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SecurityFootage.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class EventEntityRefactored : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ErrorMessage",
                table: "EventQueue");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ErrorMessage",
                table: "EventQueue",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
