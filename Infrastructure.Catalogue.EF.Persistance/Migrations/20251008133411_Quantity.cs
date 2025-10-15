using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Catalogue.EF.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Quantity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AvailableQuantity",
                table: "Products",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "CategoryWithLevels",
                columns: table => new
                {
                    CategoryID = table.Column<int>(type: "int", nullable: false),
                    ParentID = table.Column<int>(type: "int", nullable: true),
                    CategoryName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DepthRelative = table.Column<int>(type: "int", nullable: false),
                    Lineage = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CategoryWithLevels");

            migrationBuilder.DropColumn(
                name: "AvailableQuantity",
                table: "Products");
        }
    }
}
