using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobsService.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "jobs",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    symbol = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    buy_exchange = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    buy_contract = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    sell_exchange = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    sell_contract = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    type = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    state = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    spread_perc = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    size = table.Column<decimal>(type: "numeric(18,8)", precision: 18, scale: 8, nullable: false),
                    chunk_size = table.Column<decimal>(type: "numeric(18,8)", precision: 18, scale: 8, nullable: false),
                    margin_type = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    leverage = table.Column<short>(type: "smallint", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_jobs", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_jobs_state",
                table: "jobs",
                column: "state");

            migrationBuilder.CreateIndex(
                name: "ix_jobs_symbol",
                table: "jobs",
                column: "symbol");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "jobs");
        }
    }
}
