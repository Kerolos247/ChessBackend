using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChessBackend.Modules.Matches.Infrastructure.Persistence.Migrations
{
    public partial class AddCompositeIndexUserIdPlayedAtUtc : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Matches_UserId",
                table: "Matches");

            migrationBuilder.CreateIndex(
                name: "IX_Matches_UserId_PlayedAtUtc",
                table: "Matches",
                columns: new[] { "UserId", "PlayedAtUtc" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Matches_UserId_PlayedAtUtc",
                table: "Matches");

            migrationBuilder.CreateIndex(
                name: "IX_Matches_UserId",
                table: "Matches",
                column: "UserId");
        }
    }
}
