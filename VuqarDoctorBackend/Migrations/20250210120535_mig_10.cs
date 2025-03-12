using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VuqarDoctorBackend.Migrations
{
    /// <inheritdoc />
    public partial class mig_10 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Points",
                table: "Treatments",
                newName: "Organs");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Organs",
                table: "Treatments",
                newName: "Points");
        }
    }
}
