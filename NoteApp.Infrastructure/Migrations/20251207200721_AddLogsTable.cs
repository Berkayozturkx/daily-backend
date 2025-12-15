using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NoteApp.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddLogsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_EventLogs",
                table: "EventLogs");

            migrationBuilder.RenameTable(
                name: "EventLogs",
                newName: "Logs");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Logs",
                table: "Logs",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Logs",
                table: "Logs");

            migrationBuilder.RenameTable(
                name: "Logs",
                newName: "EventLogs");

            migrationBuilder.AddPrimaryKey(
                name: "PK_EventLogs",
                table: "EventLogs",
                column: "Id");
        }
    }
}
