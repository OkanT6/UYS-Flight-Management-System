using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FlightArchive.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class mig_1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "archived_flight_events",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    flight_id = table.Column<Guid>(type: "uuid", nullable: false),
                    event_id = table.Column<Guid>(type: "uuid", nullable: false),
                    event_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    flight_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    airline_iata_code = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    flight_number = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    aircraft_type_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    origin_icao_code = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: false),
                    destination_icao_code = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: false),
                    flight_date = table.Column<DateOnly>(type: "date", nullable: false),
                    scheduled_departure_time = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    scheduled_arrival_time = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    actual_departure_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    actual_arrival_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    flight_status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    previous_status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    change_description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    cancellation_reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    flight_type_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    version = table.Column<int>(type: "integer", nullable: false),
                    event_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    archived_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                    payload_json = table.Column<string>(type: "jsonb", nullable: false),
                    kafka_partition = table.Column<int>(type: "integer", nullable: true),
                    kafka_offset = table.Column<long>(type: "bigint", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_archived_flight_events", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_archived_flight_events_airline",
                table: "archived_flight_events",
                column: "airline_iata_code");

            migrationBuilder.CreateIndex(
                name: "ix_archived_flight_events_date_airline",
                table: "archived_flight_events",
                columns: new[] { "flight_date", "airline_iata_code" });

            migrationBuilder.CreateIndex(
                name: "ix_archived_flight_events_event_time",
                table: "archived_flight_events",
                column: "event_time");

            migrationBuilder.CreateIndex(
                name: "ix_archived_flight_events_event_type",
                table: "archived_flight_events",
                column: "event_type");

            migrationBuilder.CreateIndex(
                name: "ix_archived_flight_events_flight_date",
                table: "archived_flight_events",
                column: "flight_date");

            migrationBuilder.CreateIndex(
                name: "ix_archived_flight_events_flight_id",
                table: "archived_flight_events",
                column: "flight_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "archived_flight_events");
        }
    }
}
