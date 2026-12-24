using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FazSeller.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AgregarAuditoriaPagos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "created_by_user_id",
                table: "purchase_payments",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "updated_by_user_id",
                table: "purchase_payments",
                type: "bigint",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "created_by_user_id",
                table: "purchase_payments");

            migrationBuilder.DropColumn(
                name: "updated_by_user_id",
                table: "purchase_payments");
        }
    }
}
