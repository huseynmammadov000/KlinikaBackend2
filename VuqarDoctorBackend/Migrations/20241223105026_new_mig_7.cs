using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VuqarDoctorBackend.Migrations
{
    /// <inheritdoc />
    public partial class new_mig_7 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UST",
                table: "Treatments",
                type: "int",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UST",
                table: "Treatments");
        }
    }
}
