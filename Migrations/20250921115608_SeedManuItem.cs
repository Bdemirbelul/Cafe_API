using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace VuePorjectApi.Migrations
{
    /// <inheritdoc />
    public partial class SeedManuItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "MenuItems",
                columns: new[] { "Id", "Category", "Description", "Image", "Name", "Price", "SpecialTag" },
                values: new object[,]
                {
                    { 9, "Dessert", "Creamy cheesecake layered with caramel and topped with crunchy Biscoff crumble.", "", "Lotus Biscoff Cheesecake", 5.9900000000000002, "Best Seller" },
                    { 10, "Dessert", "Shiny marble-glazed chocolate mousse dome with a cosmic look and rich taste.", "", "Galaxy Mousse Dome", 6.4900000000000002, "New" },
                    { 11, "Dessert", "Cinnamon-sugar coated churros served with warm chocolate and caramel dips.", "", "Churro Bites", 4.4900000000000002, "Popular" },
                    { 12, "Drink", "A creamy strawberry shake blended with cake crumbs and topped with whipped cream.", "", "Strawberry Shortcake Frappe", 5.29, "Seasonal" },
                    { 13, "Dessert", "Giant cookie with a gooey Nutella-filled center, served warm.", "", "Nutella Lava Cookie", 3.9900000000000002, "Hot" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "MenuItems",
                keyColumn: "Id",
                keyValue: 13);
        }
    }
}
