using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pulse.Processor.Migrations;

/// <inheritdoc />
public partial class AddOriginalPackageIdUniqueIndex : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        _ = migrationBuilder.CreateTable(
            name: "ProcessedPackages",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OriginalPackageId = table.Column<Guid>(type: "uuid", nullable: false),
                Grade = table.Column<int>(type: "integer", nullable: false),
                ProcessedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table => _ = table.PrimaryKey("PK_ProcessedPackages", x => x.Id));

        _ = migrationBuilder.CreateIndex(
            name: "IX_ProcessedPackages_OriginalPackageId",
            table: "ProcessedPackages",
            column: "OriginalPackageId",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        _ = migrationBuilder.DropTable(
            name: "ProcessedPackages");
    }
}