using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BoardAPI.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "boardservice");

            migrationBuilder.CreateTable(
                name: "board",
                schema: "boardservice",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    expiry_date = table.Column<DateOnly>(type: "date", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    mountain_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tour_time = table.Column<int>(type: "integer", nullable: false),
                    difficulty = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_board", x => x.id);
                    table.CheckConstraint("ck_board_difficulty_range", "difficulty BETWEEN 1 AND 5");
                    table.CheckConstraint("ck_board_tour_time_positive", "tour_time > 0");
                });

            migrationBuilder.CreateTable(
                name: "board_chat",
                schema: "boardservice",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    board_id = table.Column<Guid>(type: "uuid", nullable: false),
                    message = table.Column<string>(type: "text", nullable: true),
                    timestamp = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_board_chat", x => x.id);
                    table.ForeignKey(
                        name: "FK_board_chat_board_board_id",
                        column: x => x.board_id,
                        principalSchema: "boardservice",
                        principalTable: "board",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_board_chat_board_id",
                schema: "boardservice",
                table: "board_chat",
                column: "board_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "board_chat",
                schema: "boardservice");

            migrationBuilder.DropTable(
                name: "board",
                schema: "boardservice");
        }
    }
}
