using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VuqarDoctorBackend.Migrations
{
    /// <inheritdoc />
    public partial class mig_8 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DoctorForms");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DoctorForms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DoctorId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    PatientId = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<double>(type: "float", nullable: false),
                    Back = table.Column<bool>(type: "bit", nullable: false),
                    BloddPressure = table.Column<bool>(type: "bit", nullable: false),
                    Chin = table.Column<bool>(type: "bit", nullable: false),
                    Coccyx = table.Column<bool>(type: "bit", nullable: false),
                    Complaint = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HasAllergy = table.Column<bool>(type: "bit", nullable: false),
                    HasDiabetes = table.Column<bool>(type: "bit", nullable: false),
                    HasInfection = table.Column<bool>(type: "bit", nullable: false),
                    HasTrauma = table.Column<bool>(type: "bit", nullable: false),
                    HowLongPainLast = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsAkut = table.Column<bool>(type: "bit", nullable: false),
                    IsBatma = table.Column<bool>(type: "bit", nullable: false),
                    IsKut = table.Column<bool>(type: "bit", nullable: false),
                    IsXroniki = table.Column<bool>(type: "bit", nullable: false),
                    IsYanma = table.Column<bool>(type: "bit", nullable: false),
                    IsZonklayici = table.Column<bool>(type: "bit", nullable: false),
                    LeftEar = table.Column<bool>(type: "bit", nullable: false),
                    LeftElbow = table.Column<bool>(type: "bit", nullable: false),
                    LeftHeel = table.Column<bool>(type: "bit", nullable: false),
                    LeftHip = table.Column<bool>(type: "bit", nullable: false),
                    LeftKnee = table.Column<bool>(type: "bit", nullable: false),
                    LeftShoulder = table.Column<bool>(type: "bit", nullable: false),
                    LeftWrist = table.Column<bool>(type: "bit", nullable: false),
                    MedicineIntake = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Neck = table.Column<bool>(type: "bit", nullable: false),
                    OldDisease = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PainFactors = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PainLevel = table.Column<int>(type: "int", nullable: false),
                    PatientName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RightEar = table.Column<bool>(type: "bit", nullable: false),
                    RightElbow = table.Column<bool>(type: "bit", nullable: false),
                    RightHeel = table.Column<bool>(type: "bit", nullable: false),
                    RightHip = table.Column<bool>(type: "bit", nullable: false),
                    RightKnee = table.Column<bool>(type: "bit", nullable: false),
                    RightShoulder = table.Column<bool>(type: "bit", nullable: false),
                    RightWrist = table.Column<bool>(type: "bit", nullable: false),
                    Spine = table.Column<bool>(type: "bit", nullable: false),
                    SpreadingAreasPain = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VisitDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    VitaminD = table.Column<bool>(type: "bit", nullable: false),
                    Waist = table.Column<bool>(type: "bit", nullable: false),
                    WhenDidItStart = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WhenPainOccurs = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    painRelievingFactors = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoctorForms", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DoctorForms_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DoctorForms_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_DoctorForms_DoctorId",
                table: "DoctorForms",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorForms_PatientId",
                table: "DoctorForms",
                column: "PatientId",
                unique: true);
        }
    }
}
