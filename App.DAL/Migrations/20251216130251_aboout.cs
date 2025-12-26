using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.DAL.Migrations
{
    /// <inheritdoc />
    public partial class aboout : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "AboutSections",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FacebookUrl",
                table: "AboutSections",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InstagramUrl",
                table: "AboutSections",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LinkedInUrl",
                table: "AboutSections",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Phone",
                table: "AboutSections",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TwitterUrl",
                table: "AboutSections",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WeekdaysHours",
                table: "AboutSections",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "WeekendHours",
                table: "AboutSections",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Address",
                table: "AboutSections");

            migrationBuilder.DropColumn(
                name: "FacebookUrl",
                table: "AboutSections");

            migrationBuilder.DropColumn(
                name: "InstagramUrl",
                table: "AboutSections");

            migrationBuilder.DropColumn(
                name: "LinkedInUrl",
                table: "AboutSections");

            migrationBuilder.DropColumn(
                name: "Phone",
                table: "AboutSections");

            migrationBuilder.DropColumn(
                name: "TwitterUrl",
                table: "AboutSections");

            migrationBuilder.DropColumn(
                name: "WeekdaysHours",
                table: "AboutSections");

            migrationBuilder.DropColumn(
                name: "WeekendHours",
                table: "AboutSections");
        }
    }
}
