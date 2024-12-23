using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VuqarDoctorBackend.Migrations
{
    /// <inheritdoc />
    public partial class new_mig_5 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<float>(
                name: "RemainingAmount",
                table: "Treatments",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.CreateTable(
                name: "ReabitoloqTreatments",
                columns: table => new
                {
                    ReabitoloqId = table.Column<int>(type: "int", nullable: false),
                    TreatmentId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReabitoloqTreatments", x => new { x.ReabitoloqId, x.TreatmentId });
                    table.ForeignKey(
                        name: "FK_ReabitoloqTreatments_Reabitoloqs_ReabitoloqId",
                        column: x => x.ReabitoloqId,
                        principalTable: "Reabitoloqs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReabitoloqTreatments_Treatments_TreatmentId",
                        column: x => x.TreatmentId,
                        principalTable: "Treatments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ReabitoloqTreatments_TreatmentId",
                table: "ReabitoloqTreatments",
                column: "TreatmentId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ReabitoloqTreatments");

            migrationBuilder.DropColumn(
                name: "RemainingAmount",
                table: "Treatments");
        }
    }
}
