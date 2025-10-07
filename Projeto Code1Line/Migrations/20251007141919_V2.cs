using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Projeto_Code1Line.Migrations
{
    /// <inheritdoc />
    public partial class V2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TempoEmUsoSegundos",
                table: "Monitoramentos",
                newName: "TempoEmUsoMinutos");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "TempoEmUsoMinutos",
                table: "Monitoramentos",
                newName: "TempoEmUsoSegundos");
        }
    }
}
