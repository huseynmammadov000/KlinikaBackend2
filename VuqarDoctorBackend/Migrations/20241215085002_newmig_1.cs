using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VuqarDoctorBackend.Migrations
{
    /// <inheritdoc />
    public partial class newmig_1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "Amount",
                table: "Treatments",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<bool>(
                name: "Back",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BloddPressure",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Chin",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Coccyx",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Complaint",
                table: "Treatments",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "HasAllergy",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HasDiabetes",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HasInfection",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HasTrauma",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "HowLongPainLast",
                table: "Treatments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsAkut",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsBatma",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsKut",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsXroniki",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsYanma",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsZonklayici",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "LeftEar",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "LeftElbow",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "LeftHeel",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "LeftHip",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "LeftKnee",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "LeftShoulder",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "LeftWrist",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "MedicineIntake",
                table: "Treatments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Neck",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "OldDisease",
                table: "Treatments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PainFactors",
                table: "Treatments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PainLevel",
                table: "Treatments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "PatientName",
                table: "Treatments",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "RightEar",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RightElbow",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RightHeel",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RightHip",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RightKnee",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RightShoulder",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RightWrist",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Spine",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "SpreadingAreasPain",
                table: "Treatments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "VisitDate",
                table: "Treatments",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<bool>(
                name: "VitaminD",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Waist",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "WhenDidItStart",
                table: "Treatments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "WhenPainOccurs",
                table: "Treatments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "painRelievingFactors",
                table: "Treatments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Amount",
                table: "DoctorForms",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<DateTime>(
                name: "VisitDate",
                table: "DoctorForms",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Amount",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Back",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "BloddPressure",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Chin",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Coccyx",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Complaint",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "HasAllergy",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "HasDiabetes",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "HasInfection",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "HasTrauma",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "HowLongPainLast",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "IsAkut",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "IsBatma",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "IsKut",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "IsXroniki",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "IsYanma",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "IsZonklayici",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "LeftEar",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "LeftElbow",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "LeftHeel",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "LeftHip",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "LeftKnee",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "LeftShoulder",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "LeftWrist",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "MedicineIntake",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Neck",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "OldDisease",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "PainFactors",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "PainLevel",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "PatientName",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "RightEar",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "RightElbow",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "RightHeel",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "RightHip",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "RightKnee",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "RightShoulder",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "RightWrist",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Spine",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "SpreadingAreasPain",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "VisitDate",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "VitaminD",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Waist",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "WhenDidItStart",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "WhenPainOccurs",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "painRelievingFactors",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Amount",
                table: "DoctorForms");

            migrationBuilder.DropColumn(
                name: "VisitDate",
                table: "DoctorForms");
        }
    }
}
