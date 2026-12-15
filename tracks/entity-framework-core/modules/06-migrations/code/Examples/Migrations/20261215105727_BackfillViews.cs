using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Examples.Migrations;

/// <inheritdoc />
public partial class _20261215105727_BackfillViews : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Data migration: give existing posts a starting value.
        migrationBuilder.Sql("UPDATE \"Posts\" SET \"Views\" = length(\"Title\")");

    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {

    }
}
