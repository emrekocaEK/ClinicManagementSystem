using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClinicManagement.Migrations
{
    /// <inheritdoc />
    public partial class updatedColumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AppointmentId",
                table: "VaccinationRecords",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VeterinarianId",
                table: "VaccinationRecords",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_VaccinationRecords_AppointmentId",
                table: "VaccinationRecords",
                column: "AppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_VaccinationRecords_VeterinarianId",
                table: "VaccinationRecords",
                column: "VeterinarianId");

            migrationBuilder.AddForeignKey(
                name: "FK_VaccinationRecords_Appointments_AppointmentId",
                table: "VaccinationRecords",
                column: "AppointmentId",
                principalTable: "Appointments",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_VaccinationRecords_Veterinarians_VeterinarianId",
                table: "VaccinationRecords",
                column: "VeterinarianId",
                principalTable: "Veterinarians",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_VaccinationRecords_Appointments_AppointmentId",
                table: "VaccinationRecords");

            migrationBuilder.DropForeignKey(
                name: "FK_VaccinationRecords_Veterinarians_VeterinarianId",
                table: "VaccinationRecords");

            migrationBuilder.DropIndex(
                name: "IX_VaccinationRecords_AppointmentId",
                table: "VaccinationRecords");

            migrationBuilder.DropIndex(
                name: "IX_VaccinationRecords_VeterinarianId",
                table: "VaccinationRecords");

            migrationBuilder.DropColumn(
                name: "AppointmentId",
                table: "VaccinationRecords");

            migrationBuilder.DropColumn(
                name: "VeterinarianId",
                table: "VaccinationRecords");
        }
    }
}
