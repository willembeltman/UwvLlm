using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UwvLlm.Infrastructure.Data.Migrations;

/// <inheritdoc />
public partial class _20261222235307_UpgradeGapi008Beta : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Method",
            table: "UserIpSessionTokenRouteRequests",
            type: "nvarchar(1024)",
            maxLength: 1024,
            nullable: false,
            defaultValue: "");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Method",
            table: "UserIpSessionTokenRouteRequests");
    }
}
