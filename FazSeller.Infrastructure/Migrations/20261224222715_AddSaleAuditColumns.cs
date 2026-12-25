using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FazSeller.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSaleAuditColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_product_stocks_warehouses_warehouse_id",
                table: "product_stocks");

            migrationBuilder.AddColumn<string>(
                name: "cancel_reason",
                table: "sales",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "cancelled_at",
                table: "sales",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "cancelled_by_user_id",
                table: "sales",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "created_by_user_id",
                table: "sales",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "updated_by_user_id",
                table: "sales",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "fk_product_stocks_warehouses_warehouse_id",
                table: "product_stocks",
                column: "warehouse_id",
                principalTable: "warehouses",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_product_stocks_warehouses_warehouse_id",
                table: "product_stocks");

            migrationBuilder.DropColumn(
                name: "cancel_reason",
                table: "sales");

            migrationBuilder.DropColumn(
                name: "cancelled_at",
                table: "sales");

            migrationBuilder.DropColumn(
                name: "cancelled_by_user_id",
                table: "sales");

            migrationBuilder.DropColumn(
                name: "created_by_user_id",
                table: "sales");

            migrationBuilder.DropColumn(
                name: "updated_by_user_id",
                table: "sales");

            migrationBuilder.AddForeignKey(
                name: "fk_product_stocks_warehouses_warehouse_id",
                table: "product_stocks",
                column: "warehouse_id",
                principalTable: "warehouses",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
