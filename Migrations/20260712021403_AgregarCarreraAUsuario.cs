using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProyectoFinal_MoraCristian.Migrations
{
    /// <inheritdoc />
    public partial class AgregarCarreraAUsuario : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CarreraCodigo",
                table: "AspNetUsers",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_CarreraCodigo",
                table: "AspNetUsers",
                column: "CarreraCodigo");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Carreras_CarreraCodigo",
                table: "AspNetUsers",
                column: "CarreraCodigo",
                principalTable: "Carreras",
                principalColumn: "Codigo");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_Carreras_CarreraCodigo",
                table: "AspNetUsers");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_CarreraCodigo",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "CarreraCodigo",
                table: "AspNetUsers");
        }
    }
}
