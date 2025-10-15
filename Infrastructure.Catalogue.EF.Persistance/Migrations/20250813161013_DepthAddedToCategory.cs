using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Catalogue.EF.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class DepthAddedToCategory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Depth",
                table: "Categories",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Depth",
                table: "Categories");
        }
    }
}
