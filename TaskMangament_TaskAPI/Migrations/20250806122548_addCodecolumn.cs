using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaskMangament_TaskAPI.Migrations
{
    /// <inheritdoc />
    public partial class addCodecolumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "VerificationCodes",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Code",
                table: "VerificationCodes");
        }
    }
}
