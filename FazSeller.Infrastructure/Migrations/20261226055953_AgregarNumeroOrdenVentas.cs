using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FazSeller.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AgregarNumeroOrdenVentas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_sales_platform_account_id",
                table: "sales");

            migrationBuilder.AddColumn<string>(
                name: "platform_order_number",
                table: "sales",
                type: "character varying(60)",
                maxLength: 60,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_sales_platform_account_id_platform_order_number",
                table: "sales",
                columns: new[] { "platform_account_id", "platform_order_number" },
                unique: true,
                filter: "platform_order_number IS NOT NULL AND status <> 'Cancelled'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_sales_platform_account_id_platform_order_number",
                table: "sales");

            migrationBuilder.DropColumn(
                name: "platform_order_number",
                table: "sales");

            migrationBuilder.CreateIndex(
                name: "ix_sales_platform_account_id",
                table: "sales",
                column: "platform_account_id");
        }
    }
}
