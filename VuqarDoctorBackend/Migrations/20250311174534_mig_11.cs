using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VuqarDoctorBackend.Migrations
{
    /// <inheritdoc />
    public partial class mig_11 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AchillesHipo",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "AchillesHipr",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "AchillesL",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "AchillesN",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "AchillesR",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "AdamTestMinus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "AdamTestPlus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "AdhesivkapsulitL",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "AdhesivkapsulitMinus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "AdhesivkapsulitPlus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "AdhesivkapsulitR",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "AdsonsL",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "AdsonsMinus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "AdsonsPlus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "AdsonsR",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "AntDrawL",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "AntDrawMinus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "AntDrawPlus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "AntDrawR",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BabinskiL",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BabinskiMinus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BabinskiPlus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BabinskiR",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Biceps0",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Biceps1",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Biceps2",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Biceps3",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Biceps4",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Biceps5",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BicepsHipo",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BicepsHipr",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BicepsL",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BicepsN",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BicepsR",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BilekEkst0",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BilekEkst1",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BilekEkst2",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BilekEkst3",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BilekEkst4",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BilekEkst5",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BilekFlek0",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BilekFlek1",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BilekFlek2",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BilekFlek3",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BilekFlek4",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BilekFlek5",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BrachioradialisHipo",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BrachioradialisHipr",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BrachioradialisL",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BrachioradialisN",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BrachioradialisR",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BraggradL",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BraggradMinus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BraggradPlus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BraggradR",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BursitL",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BursitMinus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BursitPlus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "BursitR",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "C4Hipo",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "C4Hipr",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "C4N",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "C5Hipo",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "C5Hipr",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "C5N",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "C6Hipo",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "C6Hipr",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "C6N",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "C7Hipo",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "C7Hipr",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "C7N",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "C8Hipo",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "C8Hipr",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "C8N",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Deltoid0",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Deltoid1",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Deltoid2",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Deltoid3",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Deltoid4",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Deltoid5",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "DistraksiyonL",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "DistraksiyonLDiz",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "DistraksiyonMinus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "DistraksiyonMinusDiz",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "DistraksiyonPlus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "DistraksiyonPlusDiz",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "DistraksiyonR",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "DistraksiyonRDiz",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "EHallucis0",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "EHallucis1",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "EHallucis2",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "EHallucis3",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "EHallucis4",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "EHallucis5",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Ekstansiyon225Empty",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Ekstansiyon225Pain",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Ekstansiyon225Pull",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Ekstansiyon60Empty",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Ekstansiyon60Pain",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Ekstansiyon60Pull",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "FabrePatrickL",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "FabrePatrickMinus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "FabrePatrickPlus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "FabrePatrickR",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Fleksiyon260Empty",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Fleksiyon260Pain",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Fleksiyon260Pull",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Fleksiyon50Empty",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Fleksiyon50Pain",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Fleksiyon50Pull",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "GastroSoleus0",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "GastroSoleus1",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "GastroSoleus2",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "GastroSoleus3",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "GastroSoleus4",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "GastroSoleus5",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "GozHrkMinus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "GozHrkPlus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Hamstrings0",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Hamstrings1",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Hamstrings2",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Hamstrings3",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Hamstrings4",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Hamstrings5",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HoffmanL",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HoffmanMinus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HoffmanPlus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "HoffmanR",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "KlonusL",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "KlonusMinus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "KlonusPlus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "KlonusR",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "KompresyonL",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "KompresyonLDiz",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "KompresyonMinus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "KompresyonMinusDiz",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "KompresyonPlus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "KompresyonPlusDiz",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "KompresyonR",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "KompresyonRDiz",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "L1Hipo",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "L1Hipr",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "L1N",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "L2Hipo",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "L2Hipr",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "L2N",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "L3Hipo",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "L3Hipr",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "L3N",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "L4Hipo",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "L4Hipr",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "L4N",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "L5Hipo",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "L5Hipr",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "L5N",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "LasequeL",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "LasequeMinus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "LasequePlus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "LasequeR",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "LastStabiliteL",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "LastStabiliteMinus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "LastStabilitePlus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "LastStabiliteR",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "LaterapiFlekMinus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "LaterapiFlekPlus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "MedStabiliteL",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "MedStabiliteMinus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "MedStabilitePlus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "MedStabiliteR",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "NachlasL",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "NachlasMinus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "NachlasPlus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "NachlasR",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ODonoghuesL",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ODonoghuesMinus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ODonoghuesPlus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ODonoghuesR",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "OcculomotorMinus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "OcculomotorPlus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "OmuzDepresyonL",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "OmuzDepresyonMinus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "OmuzDepresyonPlus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "OmuzDepresyonR",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ParmAbd0",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ParmAbd1",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ParmAbd2",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ParmAbd3",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ParmAbd4",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ParmAbd5",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ParmakUcuYurumeL",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ParmakUcuYurumeMinus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ParmakUcuYurumePlus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ParmakUcuYurumeR",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "PatellaHipo",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "PatellaHipr",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "PatellaL",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "PatellaN",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "PatellaR",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "PostDrawL",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "PostDrawMinus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "PostDrawPlus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "PostDrawR",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Quadriceps0",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Quadriceps1",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Quadriceps2",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Quadriceps3",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Quadriceps4",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Quadriceps5",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RhombergMinus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "RhombergPlus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "S1Hipo",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "S1Hipr",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "S1N",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "SagLatFleksiyon225Empty",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "SagLatFleksiyon225Pain",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "SagLatFleksiyon225Pull",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "SagLatFleksiyon45Empty",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "SagLatFleksiyon45Pain",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "SagLatFleksiyon45Pull",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "SagRotasyon215Empty",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "SagRotasyon215Pain",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "SagRotasyon215Pull",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "SagRotasyon80Empty",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "SagRotasyon80Pain",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "SagRotasyon80Pull",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ShurgPlus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "SlrL",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "SlrMinus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "SlrPlus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "SlrR",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "SolLatfleksiyon225Empty",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "SolLatfleksiyon225Pain",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "SolLatfleksiyon225Pull",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "SolLatfleksiyon45Empty",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "SolLatfleksiyon45Pain",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "SolLatfleksiyon45Pull",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Solarotasyon215Empty",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Solarotasyon215Pain",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Solarotasyon215Pull",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Solarotasyon80Empty",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Solarotasyon80Pain",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Solarotasyon80Pull",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "SubLukasyonL",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "SubLukasyonMinus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "SubLukasyonPlus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "SubLukasyonR",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "SurgMinus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "T1Hipo",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "T1Hipr",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "T1N",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "TansiyonL",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "TansiyonR",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "TendonitL",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "TendonitMinus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "TendonitPlus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "TendonitR",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "TibAnterior0",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "TibAnterior1",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "TibAnterior2",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "TibAnterior3",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "TibAnterior4",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "TibAnterior5",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "TopukYurumeL",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "TopukYurumeMinus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "TopukYurumePlus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "TopukYurumeR",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Triceps0",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Triceps1",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Triceps2",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Triceps3",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Triceps4",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "Triceps5",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "TricepsHipo",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "TricepsHipr",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "TricepsL",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "TricepsN",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "TricepsR",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "VarsavaMinus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "VarsavaPlus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "WrightsL",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "WrightsMinus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "WrightsPlus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "WrightsR",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "YeomansL",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "YeomansMinus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "YeomansPlus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "YeomansR",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "YutkunmaMinus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "YutkunmaPlus",
                table: "Treatments",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AchillesHipo",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "AchillesHipr",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "AchillesL",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "AchillesN",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "AchillesR",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "AdamTestMinus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "AdamTestPlus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "AdhesivkapsulitL",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "AdhesivkapsulitMinus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "AdhesivkapsulitPlus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "AdhesivkapsulitR",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "AdsonsL",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "AdsonsMinus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "AdsonsPlus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "AdsonsR",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "AntDrawL",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "AntDrawMinus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "AntDrawPlus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "AntDrawR",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "BabinskiL",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "BabinskiMinus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "BabinskiPlus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "BabinskiR",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Biceps0",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Biceps1",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Biceps2",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Biceps3",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Biceps4",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Biceps5",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "BicepsHipo",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "BicepsHipr",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "BicepsL",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "BicepsN",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "BicepsR",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "BilekEkst0",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "BilekEkst1",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "BilekEkst2",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "BilekEkst3",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "BilekEkst4",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "BilekEkst5",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "BilekFlek0",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "BilekFlek1",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "BilekFlek2",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "BilekFlek3",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "BilekFlek4",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "BilekFlek5",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "BrachioradialisHipo",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "BrachioradialisHipr",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "BrachioradialisL",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "BrachioradialisN",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "BrachioradialisR",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "BraggradL",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "BraggradMinus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "BraggradPlus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "BraggradR",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "BursitL",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "BursitMinus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "BursitPlus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "BursitR",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "C4Hipo",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "C4Hipr",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "C4N",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "C5Hipo",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "C5Hipr",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "C5N",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "C6Hipo",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "C6Hipr",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "C6N",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "C7Hipo",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "C7Hipr",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "C7N",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "C8Hipo",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "C8Hipr",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "C8N",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Deltoid0",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Deltoid1",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Deltoid2",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Deltoid3",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Deltoid4",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Deltoid5",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "DistraksiyonL",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "DistraksiyonLDiz",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "DistraksiyonMinus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "DistraksiyonMinusDiz",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "DistraksiyonPlus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "DistraksiyonPlusDiz",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "DistraksiyonR",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "DistraksiyonRDiz",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "EHallucis0",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "EHallucis1",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "EHallucis2",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "EHallucis3",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "EHallucis4",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "EHallucis5",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Ekstansiyon225Empty",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Ekstansiyon225Pain",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Ekstansiyon225Pull",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Ekstansiyon60Empty",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Ekstansiyon60Pain",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Ekstansiyon60Pull",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "FabrePatrickL",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "FabrePatrickMinus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "FabrePatrickPlus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "FabrePatrickR",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Fleksiyon260Empty",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Fleksiyon260Pain",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Fleksiyon260Pull",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Fleksiyon50Empty",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Fleksiyon50Pain",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Fleksiyon50Pull",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "GastroSoleus0",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "GastroSoleus1",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "GastroSoleus2",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "GastroSoleus3",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "GastroSoleus4",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "GastroSoleus5",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "GozHrkMinus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "GozHrkPlus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Hamstrings0",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Hamstrings1",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Hamstrings2",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Hamstrings3",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Hamstrings4",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Hamstrings5",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "HoffmanL",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "HoffmanMinus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "HoffmanPlus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "HoffmanR",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "KlonusL",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "KlonusMinus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "KlonusPlus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "KlonusR",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "KompresyonL",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "KompresyonLDiz",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "KompresyonMinus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "KompresyonMinusDiz",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "KompresyonPlus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "KompresyonPlusDiz",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "KompresyonR",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "KompresyonRDiz",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "L1Hipo",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "L1Hipr",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "L1N",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "L2Hipo",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "L2Hipr",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "L2N",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "L3Hipo",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "L3Hipr",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "L3N",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "L4Hipo",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "L4Hipr",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "L4N",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "L5Hipo",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "L5Hipr",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "L5N",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "LasequeL",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "LasequeMinus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "LasequePlus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "LasequeR",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "LastStabiliteL",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "LastStabiliteMinus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "LastStabilitePlus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "LastStabiliteR",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "LaterapiFlekMinus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "LaterapiFlekPlus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "MedStabiliteL",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "MedStabiliteMinus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "MedStabilitePlus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "MedStabiliteR",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "NachlasL",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "NachlasMinus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "NachlasPlus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "NachlasR",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "ODonoghuesL",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "ODonoghuesMinus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "ODonoghuesPlus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "ODonoghuesR",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "OcculomotorMinus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "OcculomotorPlus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "OmuzDepresyonL",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "OmuzDepresyonMinus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "OmuzDepresyonPlus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "OmuzDepresyonR",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "ParmAbd0",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "ParmAbd1",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "ParmAbd2",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "ParmAbd3",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "ParmAbd4",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "ParmAbd5",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "ParmakUcuYurumeL",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "ParmakUcuYurumeMinus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "ParmakUcuYurumePlus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "ParmakUcuYurumeR",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "PatellaHipo",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "PatellaHipr",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "PatellaL",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "PatellaN",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "PatellaR",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "PostDrawL",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "PostDrawMinus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "PostDrawPlus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "PostDrawR",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Quadriceps0",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Quadriceps1",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Quadriceps2",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Quadriceps3",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Quadriceps4",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Quadriceps5",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "RhombergMinus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "RhombergPlus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "S1Hipo",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "S1Hipr",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "S1N",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "SagLatFleksiyon225Empty",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "SagLatFleksiyon225Pain",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "SagLatFleksiyon225Pull",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "SagLatFleksiyon45Empty",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "SagLatFleksiyon45Pain",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "SagLatFleksiyon45Pull",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "SagRotasyon215Empty",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "SagRotasyon215Pain",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "SagRotasyon215Pull",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "SagRotasyon80Empty",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "SagRotasyon80Pain",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "SagRotasyon80Pull",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "ShurgPlus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "SlrL",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "SlrMinus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "SlrPlus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "SlrR",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "SolLatfleksiyon225Empty",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "SolLatfleksiyon225Pain",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "SolLatfleksiyon225Pull",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "SolLatfleksiyon45Empty",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "SolLatfleksiyon45Pain",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "SolLatfleksiyon45Pull",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Solarotasyon215Empty",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Solarotasyon215Pain",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Solarotasyon215Pull",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Solarotasyon80Empty",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Solarotasyon80Pain",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Solarotasyon80Pull",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "SubLukasyonL",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "SubLukasyonMinus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "SubLukasyonPlus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "SubLukasyonR",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "SurgMinus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "T1Hipo",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "T1Hipr",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "T1N",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "TansiyonL",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "TansiyonR",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "TendonitL",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "TendonitMinus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "TendonitPlus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "TendonitR",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "TibAnterior0",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "TibAnterior1",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "TibAnterior2",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "TibAnterior3",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "TibAnterior4",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "TibAnterior5",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "TopukYurumeL",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "TopukYurumeMinus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "TopukYurumePlus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "TopukYurumeR",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Triceps0",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Triceps1",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Triceps2",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Triceps3",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Triceps4",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "Triceps5",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "TricepsHipo",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "TricepsHipr",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "TricepsL",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "TricepsN",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "TricepsR",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "VarsavaMinus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "VarsavaPlus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "WrightsL",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "WrightsMinus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "WrightsPlus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "WrightsR",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "YeomansL",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "YeomansMinus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "YeomansPlus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "YeomansR",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "YutkunmaMinus",
                table: "Treatments");

            migrationBuilder.DropColumn(
                name: "YutkunmaPlus",
                table: "Treatments");
        }
    }
}
