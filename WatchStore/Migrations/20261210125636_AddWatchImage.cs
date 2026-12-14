using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WatchStore.Migrations;

/// <inheritdoc />
public partial class _20261210125636_AddWatchImage : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "ImagePath",
            table: "Watches",
            type: "nvarchar(300)",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "ImagePath",
            table: "Watches");
    }
}
