using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Projeto_Code1Line.Migrations
{
    /// <inheritdoc />
    public partial class V5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Nome",
                table: "Usuarios",
                newName: "nome");

            migrationBuilder.RenameColumn(
                name: "Email",
                table: "Usuarios",
                newName: "email");

            migrationBuilder.RenameColumn(
                name: "Cargo",
                table: "Usuarios",
                newName: "cargo");

            migrationBuilder.RenameColumn(
                name: "SenhaHash",
                table: "Usuarios",
                newName: "senha");

            migrationBuilder.RenameIndex(
                name: "IX_Usuarios_Email",
                table: "Usuarios",
                newName: "IX_Usuarios_email");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "nome",
                table: "Usuarios",
                newName: "Nome");

            migrationBuilder.RenameColumn(
                name: "email",
                table: "Usuarios",
                newName: "Email");

            migrationBuilder.RenameColumn(
                name: "cargo",
                table: "Usuarios",
                newName: "Cargo");

            migrationBuilder.RenameColumn(
                name: "senha",
                table: "Usuarios",
                newName: "SenhaHash");

            migrationBuilder.RenameIndex(
                name: "IX_Usuarios_email",
                table: "Usuarios",
                newName: "IX_Usuarios_Email");
        }
    }
}
