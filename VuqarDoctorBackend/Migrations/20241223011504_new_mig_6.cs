using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VuqarDoctorBackend.Migrations
{
    /// <inheritdoc />
    public partial class new_mig_6 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Time",
                table: "Treatments",
                newName: "Minute");

            migrationBuilder.AddColumn<string>(
                name: "Hour",
                table: "Treatments",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Hour",
                table: "Treatments");

            migrationBuilder.RenameColumn(
                name: "Minute",
                table: "Treatments",
                newName: "Time");
        }
    }
}
