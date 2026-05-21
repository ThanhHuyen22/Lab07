using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lab07.Migrations
{
    /// <inheritdoc />
    public partial class AddProductImages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Update ảnh cũ
            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1,
                column: "ImageUrl",
                value: "son-dior.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2,
                column: "ImageUrl",
                value: "kem-duong-laneige.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3,
                column: "ImageUrl",
                value: "cerave.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4,
                column: "ImageUrl",
                value: "nuoc-hoa-chanel.jpg");

            
            migrationBuilder.InsertData(
                table: "Products",
                columns: new[]
                {
                    "ProductId",
                    "ProductName",
                    "Price",
                    "CategoryId",
                    "ImageUrl"
                },
                values: new object[,]
                {
                    {
                        5,
                        "Son MAC Ruby Woo",
                        650000,
                        1,
                        "mac-rubywoo.jpg"
                    },

                    {
                        6,
                        "Kem chống nắng Anessa",
                        420000,
                        2,
                        "anessa.jpg"
                    },

                    {
                        7,
                        "Sữa rửa mặt Senka",
                        120000,
                        3,
                        "senka.jpg"
                    },

                    {
                        8,
                        "Nước hoa Dior Sauvage",
                        2500000,
                        4,
                        "dior-sauvage.jpg"
                    },

                    {
                        9,
                        "Son Black Rouge",
                        180000,
                        1,
                        "black-rouge.jpg"
                    },

                    {
                        10,
                        "Kem dưỡng Innisfree",
                        380000,
                        2,
                        "innisfree.jpg"
                    }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10);
        }
    }
}