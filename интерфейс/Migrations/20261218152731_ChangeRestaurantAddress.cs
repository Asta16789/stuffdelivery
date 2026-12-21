using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace интерфейс.Migrations
{
    /// <inheritdoc />
    public partial class ChangeRestaurantAddress : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FromAddress_X",
                table: "Orders");

            migrationBuilder.RenameColumn(
                name: "FromAddress_Y",
                table: "Orders",
                newName: "TagRest");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TagRest",
                table: "Orders",
                newName: "FromAddress_Y");

            migrationBuilder.AddColumn<int>(
                name: "FromAddress_X",
                table: "Orders",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }
    }
}
