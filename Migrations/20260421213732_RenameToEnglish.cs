using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProjetoDBZ.Migrations
{
    /// <inheritdoc />
    public partial class RenameToEnglish : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "DBZ",
                newName: "Characters");

            migrationBuilder.RenameColumn(
                name: "Nome",
                table: "Characters",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "Tipo",
                table: "Characters",
                newName: "Type");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Type",
                table: "Characters",
                newName: "Tipo");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Characters",
                newName: "Nome");

            migrationBuilder.RenameTable(
                name: "Characters",
                newName: "DBZ");
        }
    }
}
