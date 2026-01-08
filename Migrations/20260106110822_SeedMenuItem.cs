using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Fusion_API.Migrations
{
    /// <inheritdoc />
    public partial class SeedMenuItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "MenuItems",
                columns: new[] { "Id", "Category", "Description", "Image", "Name", "Price", "SpecialTag" },
                values: new object[,]
                {
                    { 1, "Appetizer", "Classic tomato soup with herbs", "", "Tomato Soup", 5.5, "Hot" },
                    { 2, "Appetizer", "Fresh lettuce with Caesar dressing", "", "Caesar Salad", 6.0, "" },
                    { 3, "Appetizer", "Crispy potato-filled pastry", "", "Samosa", 3.5, "Spicy" },
                    { 4, "Main Course", "Stir-fried noodles with chicken", "", "Chicken Noodles", 9.5, "Chef Special" },
                    { 5, "Main Course", "Fresh fish grilled with spices", "", "Grilled Fish", 12.0, "" },
                    { 6, "Main Course", "Classic pizza with mozzarella & tomato", "", "Margherita Pizza", 8.5, "" },
                    { 7, "Dessert", "Rich chocolate dessert", "", "Chocolate Cake", 4.0, "Sweet" },
                    { 8, "Dessert", "Vanilla ice cream with chocolate sauce", "", "Ice Cream Sundae", 3.5, "" },
                    { 9, "Dessert", "Mixed fresh fruits", "", "Fruit Salad", 3.0, "Healthy" },
                    { 10, "Appetizer", "Toasted bread with garlic butter", "", "Garlic Bread", 2.5, "" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 10);
        }
    }
}
