using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Aprovo.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddTicketsAndPush : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RequestItems_Requests_RequestId",
                table: "RequestItems");

            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "Requests",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EquipmentId",
                table: "RequestItems",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RequestTicketId",
                table: "RequestItems",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Equipment",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Equipment", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RequestTickets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RequestId = table.Column<int>(type: "int", nullable: false),
                    TicketNumber = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RequestTickets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RequestTickets_Requests_RequestId",
                        column: x => x.RequestId,
                        principalTable: "Requests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WebPushSubscriptions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Endpoint = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    P256dh = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Auth = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WebPushSubscriptions", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RequestItems_EquipmentId",
                table: "RequestItems",
                column: "EquipmentId");

            migrationBuilder.CreateIndex(
                name: "IX_RequestItems_RequestTicketId",
                table: "RequestItems",
                column: "RequestTicketId");

            migrationBuilder.CreateIndex(
                name: "IX_RequestTickets_RequestId_TicketNumber",
                table: "RequestTickets",
                columns: new[] { "RequestId", "TicketNumber" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_RequestItems_Equipment_EquipmentId",
                table: "RequestItems",
                column: "EquipmentId",
                principalTable: "Equipment",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_RequestItems_RequestTickets_RequestTicketId",
                table: "RequestItems",
                column: "RequestTicketId",
                principalTable: "RequestTickets",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_RequestItems_Requests_RequestId",
                table: "RequestItems",
                column: "RequestId",
                principalTable: "Requests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RequestItems_Equipment_EquipmentId",
                table: "RequestItems");

            migrationBuilder.DropForeignKey(
                name: "FK_RequestItems_RequestTickets_RequestTicketId",
                table: "RequestItems");

            migrationBuilder.DropForeignKey(
                name: "FK_RequestItems_Requests_RequestId",
                table: "RequestItems");

            migrationBuilder.DropTable(
                name: "Equipment");

            migrationBuilder.DropTable(
                name: "RequestTickets");

            migrationBuilder.DropTable(
                name: "WebPushSubscriptions");

            migrationBuilder.DropIndex(
                name: "IX_RequestItems_EquipmentId",
                table: "RequestItems");

            migrationBuilder.DropIndex(
                name: "IX_RequestItems_RequestTicketId",
                table: "RequestItems");

            migrationBuilder.DropColumn(
                name: "Description",
                table: "Requests");

            migrationBuilder.DropColumn(
                name: "EquipmentId",
                table: "RequestItems");

            migrationBuilder.DropColumn(
                name: "RequestTicketId",
                table: "RequestItems");

            migrationBuilder.AddForeignKey(
                name: "FK_RequestItems_Requests_RequestId",
                table: "RequestItems",
                column: "RequestId",
                principalTable: "Requests",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
