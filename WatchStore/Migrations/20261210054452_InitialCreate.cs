using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WatchStore.Migrations;

/// <inheritdoc />
public partial class _20261210054452_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Watches",
            columns: table => new
            {
                WatchID = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Brand = table.Column<string>(type: "nvarchar(50)", nullable: false),
                ModelName = table.Column<string>(type: "nvarchar(100)", nullable: false),
                Color = table.Column<string>(type: "nvarchar(30)", nullable: false),
                Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                ReleaseDate = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Watches", x => x.WatchID);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Watches");
    }
}
