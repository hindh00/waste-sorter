using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SortReviewApi.Data.Migrations;

/// <inheritdoc />
public partial class _20261205163518_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "SortRecords",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Timestamp = table.Column<long>(type: "INTEGER", nullable: false),
                ImageId = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                PredictedCategory = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                Confidence = table.Column<double>(type: "REAL", nullable: false),
                Bin = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
                Source = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                IsNewCategory = table.Column<bool>(type: "INTEGER", nullable: false),
                Reasoning = table.Column<string>(type: "TEXT", nullable: true),
                Reviewed = table.Column<bool>(type: "INTEGER", nullable: false),
                CorrectedCategory = table.Column<string>(type: "TEXT", maxLength: 128, nullable: true),
                ReviewedAtUtc = table.Column<long>(type: "INTEGER", nullable: true),
                ReviewedBy = table.Column<string>(type: "TEXT", maxLength: 128, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SortRecords", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_SortRecords_Timestamp_ImageId",
            table: "SortRecords",
            columns: new[] { "Timestamp", "ImageId" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "SortRecords");
    }
}
