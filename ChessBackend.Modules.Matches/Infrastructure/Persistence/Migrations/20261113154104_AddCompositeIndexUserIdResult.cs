using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChessBackend.Modules.Matches.Infrastructure.Persistence.Migrations
{
    public partial class AddCompositeIndexUserIdResult : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Matches_UserId_Result",
                table: "Matches",
                columns: new[] { "UserId", "Result" });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Matches_UserId_Result",
                table: "Matches");
        }
    }
}
