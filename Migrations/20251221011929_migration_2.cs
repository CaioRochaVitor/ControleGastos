using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ControleGastos.Migrations
{
    /// <inheritdoc />
    public partial class migration_2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tb00000002",
                columns: table => new
                {
                    tb00000002_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Description = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Finality = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tb00000002", x => x.tb00000002_id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "tb00000003",
                columns: table => new
                {
                    tb00000003_id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Description = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Value = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Finality = table.Column<int>(type: "int", nullable: false),
                    tb00000002_id = table.Column<long>(type: "bigint", nullable: false),
                    tb00000001_id = table.Column<long>(type: "bigint", nullable: false),
                    ReleaseDate = table.Column<DateTime>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tb00000003", x => x.tb00000003_id);
                    table.ForeignKey(
                        name: "FK_tb00000003_tb00000001",
                        column: x => x.tb00000001_id,
                        principalTable: "tb00000001",
                        principalColumn: "tb00000001_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_tb00000003_tb00000002",
                        column: x => x.tb00000002_id,
                        principalTable: "tb00000002",
                        principalColumn: "tb00000002_id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_tb00000003_tb00000001_id",
                table: "tb00000003",
                column: "tb00000001_id");

            migrationBuilder.CreateIndex(
                name: "IX_tb00000003_tb00000002_id",
                table: "tb00000003",
                column: "tb00000002_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tb00000003");

            migrationBuilder.DropTable(
                name: "tb00000002");
        }
    }
}
