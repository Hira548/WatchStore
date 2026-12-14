using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WatchStore.Migrations;

/// <inheritdoc />
public partial class _20261211133055_AddOrders : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Orders",
            columns: table => new
            {
                OrderID = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserID = table.Column<int>(type: "int", nullable: true),
                WatchID = table.Column<int>(type: "int", nullable: true),
                WatchTitle = table.Column<string>(type: "nvarchar(150)", nullable: false),
                Quantity = table.Column<int>(type: "int", nullable: false),
                UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                TotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                CustomerName = table.Column<string>(type: "nvarchar(100)", nullable: false),
                Phone = table.Column<string>(type: "nvarchar(20)", nullable: false),
                Address = table.Column<string>(type: "nvarchar(300)", nullable: false),
                City = table.Column<string>(type: "nvarchar(60)", nullable: false),
                Notes = table.Column<string>(type: "nvarchar(500)", nullable: true),
                Status = table.Column<string>(type: "nvarchar(20)", nullable: false),
                OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Orders", x => x.OrderID);
                table.ForeignKey(
                    name: "FK_Orders_Users_UserID",
                    column: x => x.UserID,
                    principalTable: "Users",
                    principalColumn: "UserID",
                    onDelete: ReferentialAction.SetNull);
                table.ForeignKey(
                    name: "FK_Orders_Watches_WatchID",
                    column: x => x.WatchID,
                    principalTable: "Watches",
                    principalColumn: "WatchID",
                    onDelete: ReferentialAction.SetNull);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Orders_UserID",
            table: "Orders",
            column: "UserID");

        migrationBuilder.CreateIndex(
            name: "IX_Orders_WatchID",
            table: "Orders",
            column: "WatchID");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Orders");
    }
}
