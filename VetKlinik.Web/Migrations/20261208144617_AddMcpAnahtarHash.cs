using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VetKlinik.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddMcpAnahtarHash : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "McpAnahtarHash",
                table: "AspNetUsers",
                type: "TEXT",
                maxLength: 128,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "McpAnahtarOlusturmaZamani",
                table: "AspNetUsers",
                type: "TEXT",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_McpAnahtarHash",
                table: "AspNetUsers",
                column: "McpAnahtarHash");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_McpAnahtarHash",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "McpAnahtarHash",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "McpAnahtarOlusturmaZamani",
                table: "AspNetUsers");
        }
    }
}
