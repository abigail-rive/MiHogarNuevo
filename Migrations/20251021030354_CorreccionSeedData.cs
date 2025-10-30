// Migrations/20251021030354_CorreccionSeedData.cs
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiHogarNuevo.Migrations
{
    /// <inheritdoc />
    public partial class CorreccionSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RutaImagen",
                table: "Propiedades",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RutaImagen",
                table: "Propiedades");
        }
    }
}
