using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WatchStore.Migrations;

/// <inheritdoc />
public partial class _20261210123400_AddUserRole : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Role",
            table: "Users",
            type: "nvarchar(20)",
            nullable: false,
            defaultValue: "User");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Role",
            table: "Users");
    }
}
