using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ReferenceManager.Infrastructure.Migrations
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
                name: "AircraftTypes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    TypeCode = table.Column<string>(type: "varchar(4)", maxLength: 4, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IcaoCode = table.Column<string>(type: "varchar(4)", maxLength: 4, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Manufacturer = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Model = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    SeatCapacity = table.Column<int>(type: "int", nullable: true),
                    MaxRange = table.Column<int>(type: "int", nullable: true),
                    CruiseSpeed = table.Column<int>(type: "int", nullable: true),
                    Category = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Status = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    CreatedBy = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    UpdatedBy = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AircraftTypes", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Airlines",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    IcaoCode = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IataCode = table.Column<string>(type: "varchar(2)", maxLength: 2, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Country = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    LogoUrl = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Status = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    CreatedBy = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    UpdatedBy = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Airlines", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "FlightTypes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    Code = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Name = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Description = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    CreatedBy = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    UpdatedBy = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FlightTypes", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Stations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    IcaoCode = table.Column<string>(type: "varchar(4)", maxLength: 4, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IataCode = table.Column<string>(type: "varchar(3)", maxLength: 3, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    City = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Country = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    CountryCode = table.Column<string>(type: "varchar(2)", maxLength: 2, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Timezone = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Latitude = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: true),
                    Longitude = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    CreatedBy = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    UpdatedBy = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stations", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Routes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    OriginStationId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    DestinationStationId = table.Column<Guid>(type: "char(36)", nullable: false, collation: "ascii_general_ci"),
                    RouteCode = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Distance = table.Column<int>(type: "int", nullable: true),
                    FlightDuration = table.Column<int>(type: "int", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    CreatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    CreatedBy = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci"),
                    UpdatedBy = table.Column<Guid>(type: "char(36)", nullable: true, collation: "ascii_general_ci")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Routes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Routes_Stations_DestinationStationId",
                        column: x => x.DestinationStationId,
                        principalTable: "Stations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Routes_Stations_OriginStationId",
                        column: x => x.OriginStationId,
                        principalTable: "Stations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.InsertData(
                table: "AircraftTypes",
                columns: new[] { "Id", "Category", "CreatedAt", "CreatedBy", "CruiseSpeed", "IcaoCode", "Manufacturer", "MaxRange", "Model", "SeatCapacity", "Status", "TypeCode", "UpdatedAt", "UpdatedBy" },
                values: new object[,]
                {
                    { new Guid("11111111-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Narrow-body", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 840, "A320", "Airbus", 6100, "A320-200", 180, 1, "A320", null, null },
                    { new Guid("22222222-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Narrow-body", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 840, "A321", "Airbus", 5950, "A321-200", 220, 1, "A321", null, null },
                    { new Guid("33333333-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Narrow-body", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 840, "A20N", "Airbus", 6500, "A320neo", 180, 1, "A20N", null, null },
                    { new Guid("44444444-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Narrow-body", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 850, "B738", "Boeing", 5765, "737-800", 189, 1, "B738", null, null },
                    { new Guid("55555555-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Wide-body", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 905, "B77W", "Boeing", 13650, "777-300ER", 396, 1, "B77W", null, null },
                    { new Guid("66666666-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Wide-body", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, 903, "B789", "Boeing", 14140, "787-9 Dreamliner", 296, 1, "B789", null, null }
                });

            migrationBuilder.InsertData(
                table: "Airlines",
                columns: new[] { "Id", "Country", "CreatedAt", "CreatedBy", "IataCode", "IcaoCode", "LogoUrl", "Name", "Status", "UpdatedAt", "UpdatedBy" },
                values: new object[,]
                {
                    { new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Türkiye", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "TK", "THY", null, "Türk Hava Yolları", 1, null, null },
                    { new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), "Türkiye", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "PC", "PGT", null, "Pegasus Airlines", 1, null, null },
                    { new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"), "Türkiye", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "XQ", "SXS", null, "SunExpress", 1, null, null },
                    { new Guid("dddddddd-dddd-dddd-dddd-dddddddddddd"), "Türkiye", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "AJ", "AJA", null, "AnadoluJet", 1, null, null }
                });

            migrationBuilder.InsertData(
                table: "FlightTypes",
                columns: new[] { "Id", "Code", "CreatedAt", "CreatedBy", "Description", "Name", "SortOrder", "Status", "UpdatedAt", "UpdatedBy" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), "PAX", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Yolcu taşıma uçuşu", "Passenger", 1, 1, null, null },
                    { new Guid("22222222-2222-2222-2222-222222222222"), "CGO", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Kargo taşıma uçuşu", "Cargo", 2, 1, null, null },
                    { new Guid("33333333-3333-3333-3333-333333333333"), "POS", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "Ferry/Teknik konumlandırma uçuşu", "Positioning", 3, 1, null, null }
                });

            migrationBuilder.InsertData(
                table: "Stations",
                columns: new[] { "Id", "City", "Country", "CountryCode", "CreatedAt", "CreatedBy", "IataCode", "IcaoCode", "Latitude", "Longitude", "Name", "Status", "Timezone", "UpdatedAt", "UpdatedBy" },
                values: new object[,]
                {
                    { new Guid("11111111-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "İstanbul", "Türkiye", "TR", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "IST", "LTFM", 41.2753m, 28.7519m, "İstanbul Havalimanı", 1, "Europe/Istanbul", null, null },
                    { new Guid("22222222-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "İstanbul", "Türkiye", "TR", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "SAW", "LTFJ", 40.8986m, 29.3092m, "Sabiha Gökçen Havalimanı", 1, "Europe/Istanbul", null, null },
                    { new Guid("33333333-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Ankara", "Türkiye", "TR", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "ESB", "LTAC", 40.1281m, 32.9951m, "Ankara Esenboğa Havalimanı", 1, "Europe/Istanbul", null, null },
                    { new Guid("44444444-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "İzmir", "Türkiye", "TR", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "ADB", "LTBJ", 38.2924m, 27.1570m, "İzmir Adnan Menderes Havalimanı", 1, "Europe/Istanbul", null, null },
                    { new Guid("55555555-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Antalya", "Türkiye", "TR", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "AYT", "LTAI", 36.8987m, 30.8005m, "Antalya Havalimanı", 1, "Europe/Istanbul", null, null },
                    { new Guid("66666666-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Muğla", "Türkiye", "TR", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "DLM", "LTBS", 36.7131m, 28.7925m, "Dalaman Havalimanı", 1, "Europe/Istanbul", null, null },
                    { new Guid("77777777-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Muğla", "Türkiye", "TR", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "BJV", "LTFE", 37.2506m, 27.6643m, "Bodrum Milas Havalimanı", 1, "Europe/Istanbul", null, null },
                    { new Guid("88888888-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), "Trabzon", "Türkiye", "TR", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null, "TZX", "LTCG", 40.9950m, 39.7897m, "Trabzon Havalimanı", 1, "Europe/Istanbul", null, null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AircraftTypes_Manufacturer",
                table: "AircraftTypes",
                column: "Manufacturer");

            migrationBuilder.CreateIndex(
                name: "IX_AircraftTypes_Status",
                table: "AircraftTypes",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_AircraftTypes_TypeCode",
                table: "AircraftTypes",
                column: "TypeCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Airlines_IataCode",
                table: "Airlines",
                column: "IataCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Airlines_IcaoCode",
                table: "Airlines",
                column: "IcaoCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Airlines_Status",
                table: "Airlines",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_FlightTypes_Code",
                table: "FlightTypes",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FlightTypes_SortOrder",
                table: "FlightTypes",
                column: "SortOrder");

            migrationBuilder.CreateIndex(
                name: "IX_FlightTypes_Status",
                table: "FlightTypes",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Routes_DestinationStationId",
                table: "Routes",
                column: "DestinationStationId");

            migrationBuilder.CreateIndex(
                name: "IX_Routes_Origin_Destination",
                table: "Routes",
                columns: new[] { "OriginStationId", "DestinationStationId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Routes_OriginStationId",
                table: "Routes",
                column: "OriginStationId");

            migrationBuilder.CreateIndex(
                name: "IX_Routes_RouteCode",
                table: "Routes",
                column: "RouteCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Routes_Status",
                table: "Routes",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Stations_Country",
                table: "Stations",
                column: "Country");

            migrationBuilder.CreateIndex(
                name: "IX_Stations_IataCode",
                table: "Stations",
                column: "IataCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Stations_IcaoCode",
                table: "Stations",
                column: "IcaoCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Stations_Status",
                table: "Stations",
                column: "Status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AircraftTypes");

            migrationBuilder.DropTable(
                name: "Airlines");

            migrationBuilder.DropTable(
                name: "FlightTypes");

            migrationBuilder.DropTable(
                name: "Routes");

            migrationBuilder.DropTable(
                name: "Stations");
        }
    }
}
