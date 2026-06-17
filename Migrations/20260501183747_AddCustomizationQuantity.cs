using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Catering.Mvc.Migrations
{
    /// <inheritdoc />
    public partial class AddCustomizationQuantity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Quantity",
                table: "OrderItemCustomizations",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "OrderItemCustomizations");
        }
    }
}
