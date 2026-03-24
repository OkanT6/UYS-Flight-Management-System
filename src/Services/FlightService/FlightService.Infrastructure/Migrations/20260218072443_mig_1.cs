using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FlightService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class mig_1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Flights",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    FlightNumber = table.Column<string>(type: "varchar(4)", maxLength: 4, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    AirlineId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    AirlineIataCode = table.Column<string>(type: "varchar(2)", maxLength: 2, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    AircraftTypeId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    AircraftTypeCode = table.Column<string>(type: "varchar(4)", maxLength: 4, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    OriginStationId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    OriginIcaoCode = table.Column<string>(type: "varchar(4)", maxLength: 4, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    DestinationStationId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    DestinationIcaoCode = table.Column<string>(type: "varchar(4)", maxLength: 4, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    FlightDate = table.Column<DateOnly>(type: "date", nullable: false),
                    ScheduledDepartureTime = table.Column<TimeOnly>(type: "time(6)", nullable: false),
                    ScheduledArrivalTime = table.Column<TimeOnly>(type: "time(6)", nullable: false),
                    ActualDepartureTime = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    ActualArrivalTime = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    EstimatedDepartureTime = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    EstimatedArrivalTime = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    FlightStatus = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    FlightTypeId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    FlightTypeCode = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Remarks = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Version = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    CreatedBy = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    UpdatedBy = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Flights", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_Flights_AirlineId",
                table: "Flights",
                column: "AirlineId");

            migrationBuilder.CreateIndex(
                name: "IX_Flights_Destination_Date",
                table: "Flights",
                columns: new[] { "DestinationStationId", "FlightDate" });

            migrationBuilder.CreateIndex(
                name: "IX_Flights_FlightDate",
                table: "Flights",
                column: "FlightDate");

            migrationBuilder.CreateIndex(
                name: "IX_Flights_FlightNumber_Date",
                table: "Flights",
                columns: new[] { "AirlineIataCode", "FlightNumber", "FlightDate" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Flights_Origin_Date",
                table: "Flights",
                columns: new[] { "OriginStationId", "FlightDate" });

            migrationBuilder.CreateIndex(
                name: "IX_Flights_Status",
                table: "Flights",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Flights_Status_Date",
                table: "Flights",
                columns: new[] { "FlightStatus", "FlightDate" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Flights");
        }
    }
}
