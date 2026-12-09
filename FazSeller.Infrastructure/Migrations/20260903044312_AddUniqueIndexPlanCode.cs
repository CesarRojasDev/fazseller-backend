using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FazSeller.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddUniqueIndexPlanCode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "ix_plans_code",
                table: "plans",
                column: "code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_plans_code",
                table: "plans");
        }
    }
}
