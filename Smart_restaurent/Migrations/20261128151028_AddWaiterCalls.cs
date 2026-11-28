using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Smart_restaurent.Migrations
{
    /// <inheritdoc />
    public partial class AddWaiterCalls : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "WaiterCalls",
                columns: table => new
                {
                    WaiterCallId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RestaurantOrderId = table.Column<int>(type: "int", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    CounterId = table.Column<int>(type: "int", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WaiterCalls", x => x.WaiterCallId);
                    table.ForeignKey(
                        name: "FK_WaiterCalls_Counters_CounterId",
                        column: x => x.CounterId,
                        principalTable: "Counters",
                        principalColumn: "CounterId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WaiterCalls_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_WaiterCalls_RestaurantOrders_RestaurantOrderId",
                        column: x => x.RestaurantOrderId,
                        principalTable: "RestaurantOrders",
                        principalColumn: "RestaurantOrderId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_WaiterCalls_CounterId_Status_CreatedAtUtc",
                table: "WaiterCalls",
                columns: new[] { "CounterId", "Status", "CreatedAtUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_WaiterCalls_CustomerId",
                table: "WaiterCalls",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_WaiterCalls_RestaurantOrderId",
                table: "WaiterCalls",
                column: "RestaurantOrderId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WaiterCalls");
        }
    }
}
