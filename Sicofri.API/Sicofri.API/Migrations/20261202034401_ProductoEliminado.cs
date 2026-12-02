using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sicofri.API.Migrations
{
    /// <inheritdoc />
    public partial class ProductoEliminado : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "eliminado",
                table: "producto",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "fecha_hora_eliminado",
                table: "producto",
                type: "timestamp with time zone",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "eliminado",
                table: "producto");

            migrationBuilder.DropColumn(
                name: "fecha_hora_eliminado",
                table: "producto");
        }
    }
}
