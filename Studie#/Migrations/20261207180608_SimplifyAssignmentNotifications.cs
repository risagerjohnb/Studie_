using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Studie_.Migrations
{
    /// <inheritdoc />
    public partial class SimplifyAssignmentNotifications : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM AssignmentNotifications WHERE Type <> 1;");

            migrationBuilder.DropIndex(
                name: "IX_AssignmentNotifications_AssignmentId_UserId_Type",
                table: "AssignmentNotifications");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "AssignmentNotifications");

            migrationBuilder.CreateIndex(
                name: "IX_AssignmentNotifications_AssignmentId_UserId",
                table: "AssignmentNotifications",
                columns: new[] { "AssignmentId", "UserId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AssignmentNotifications_AssignmentId_UserId",
                table: "AssignmentNotifications");

            migrationBuilder.AddColumn<int>(
                name: "Type",
                table: "AssignmentNotifications",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_AssignmentNotifications_AssignmentId_UserId_Type",
                table: "AssignmentNotifications",
                columns: new[] { "AssignmentId", "UserId", "Type" },
                unique: true);
        }
    }
}
