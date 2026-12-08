using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Under_Inspection.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddSaveSlots : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SaveSlots",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Version = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Seed = table.Column<int>(type: "INTEGER", nullable: false),
                    FirstInspectionDate = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    EntrantCount = table.Column<int>(type: "INTEGER", nullable: false),
                    DurationSeconds = table.Column<float>(type: "REAL", nullable: false),
                    MonthsCompleted = table.Column<int>(type: "INTEGER", nullable: false),
                    Balance = table.Column<int>(type: "INTEGER", nullable: false),
                    DeferredBillTotal = table.Column<int>(type: "INTEGER", nullable: false),
                    ConsecutiveNegativeMonths = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SaveSlots", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SaveSlots");
        }
    }
}
