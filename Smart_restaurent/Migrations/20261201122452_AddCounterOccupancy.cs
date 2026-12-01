using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Smart_restaurent.Migrations
{
    /// <inheritdoc />
    public partial class AddCounterOccupancy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsOccupied",
                table: "Counters",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "OccupiedByCustomerId",
                table: "Counters",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "OccupiedSinceUtc",
                table: "Counters",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CounterSessions",
                columns: table => new
                {
                    CounterSessionId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CounterId = table.Column<int>(type: "int", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: true),
                    StartedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OrderCount = table.Column<int>(type: "int", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CounterSessions", x => x.CounterSessionId);
                    table.ForeignKey(
                        name: "FK_CounterSessions_Counters_CounterId",
                        column: x => x.CounterId,
                        principalTable: "Counters",
                        principalColumn: "CounterId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CounterSessions_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Counters_OccupiedByCustomerId",
                table: "Counters",
                column: "OccupiedByCustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_CounterSessions_CounterId_EndedAtUtc",
                table: "CounterSessions",
                columns: new[] { "CounterId", "EndedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_CounterSessions_CustomerId",
                table: "CounterSessions",
                column: "CustomerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Counters_Customers_OccupiedByCustomerId",
                table: "Counters",
                column: "OccupiedByCustomerId",
                principalTable: "Customers",
                principalColumn: "CustomerId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Counters_Customers_OccupiedByCustomerId",
                table: "Counters");

            migrationBuilder.DropTable(
                name: "CounterSessions");

            migrationBuilder.DropIndex(
                name: "IX_Counters_OccupiedByCustomerId",
                table: "Counters");

            migrationBuilder.DropColumn(
                name: "IsOccupied",
                table: "Counters");

            migrationBuilder.DropColumn(
                name: "OccupiedByCustomerId",
                table: "Counters");

            migrationBuilder.DropColumn(
                name: "OccupiedSinceUtc",
                table: "Counters");
        }
    }
}
