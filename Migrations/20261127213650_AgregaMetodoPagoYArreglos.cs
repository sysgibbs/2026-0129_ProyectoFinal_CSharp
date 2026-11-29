using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CineMVC.Migrations
{
    /// <inheritdoc />
    public partial class AgregaMetodoPagoYArreglos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "MetodoVenta",
                table: "Ventas",
                newName: "MetodoPago");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "MetodoPago",
                table: "Ventas",
                newName: "MetodoVenta");
        }
    }
}
