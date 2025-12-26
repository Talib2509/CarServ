using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.DAL.Migrations
{
    /// <inheritdoc />
    public partial class second : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Servicesss",
                table: "Servicesss");

            migrationBuilder.DropColumn(
                name: "TeamImgId",
                table: "Technicianss");

            migrationBuilder.DropColumn(
                name: "ServicesImgId",
                table: "Servicesss");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "Servicesss");

            migrationBuilder.RenameTable(
                name: "Servicesss",
                newName: "Servicess");

            migrationBuilder.AddColumn<int>(
                name: "ServiceTypeId",
                table: "Servicess",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Servicess",
                table: "Servicess",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "Service_ServiceTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServiceId = table.Column<int>(type: "int", nullable: false),
                    ServiceTypeId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Service_ServiceTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ServiceTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TypeName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServiceTypes", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Service_ServiceTypes");

            migrationBuilder.DropTable(
                name: "ServiceTypes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Servicess",
                table: "Servicess");

            migrationBuilder.DropColumn(
                name: "ServiceTypeId",
                table: "Servicess");

            migrationBuilder.RenameTable(
                name: "Servicess",
                newName: "Servicesss");

            migrationBuilder.AddColumn<int>(
                name: "TeamImgId",
                table: "Technicianss",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ServicesImgId",
                table: "Servicesss",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Type",
                table: "Servicesss",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Servicesss",
                table: "Servicesss",
                column: "Id");
        }
    }
}
