using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace FazSeller.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AgregarPreciosPorPlataforma : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_product_platforms_product_id",
                table: "product_platforms");

            migrationBuilder.AddColumn<long>(
                name: "platform_account_id",
                table: "sales",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "listing_url",
                table: "product_platforms",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            // Las publicaciones existentes conservan su precio: quedan como fijas
            migrationBuilder.AddColumn<string>(
                name: "price_mode",
                table: "product_platforms",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "Fixed");

            migrationBuilder.AddColumn<int>(
                name: "stock_limit",
                table: "product_platforms",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "fixed_cost",
                table: "platform_accounts",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "price_rounding",
                table: "platform_accounts",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "None");

            migrationBuilder.AddColumn<string>(
                name: "seller_legal_name",
                table: "platform_accounts",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "seller_ruc",
                table: "platform_accounts",
                type: "character varying(11)",
                maxLength: 11,
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "warehouse_id",
                table: "platform_accounts",
                type: "bigint",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "created_by_user_id",
                table: "executions",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "updated_by_user_id",
                table: "executions",
                type: "bigint",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "platform_pricing_rules",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    company_id = table.Column<long>(type: "bigint", nullable: false),
                    platform_account_id = table.Column<long>(type: "bigint", nullable: false),
                    category_id = table.Column<long>(type: "bigint", nullable: true),
                    commission_percent = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: true),
                    margin_percent = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_by_user_id = table.Column<long>(type: "bigint", nullable: false),
                    updated_by_user_id = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_platform_pricing_rules", x => x.id);
                    table.ForeignKey(
                        name: "fk_platform_pricing_rules_categories_category_id",
                        column: x => x.category_id,
                        principalTable: "categories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_platform_pricing_rules_companies_company_id",
                        column: x => x.company_id,
                        principalTable: "companies",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_platform_pricing_rules_platform_accounts_platform_account_id",
                        column: x => x.platform_account_id,
                        principalTable: "platform_accounts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_sales_platform_account_id",
                table: "sales",
                column: "platform_account_id");

            migrationBuilder.CreateIndex(
                name: "ix_product_platforms_product_id_platform_account_id",
                table: "product_platforms",
                columns: new[] { "product_id", "platform_account_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_platform_accounts_warehouse_id",
                table: "platform_accounts",
                column: "warehouse_id");

            migrationBuilder.CreateIndex(
                name: "ix_platform_pricing_rules_category_id",
                table: "platform_pricing_rules",
                column: "category_id");

            migrationBuilder.CreateIndex(
                name: "ix_platform_pricing_rules_company_id",
                table: "platform_pricing_rules",
                column: "company_id");

            migrationBuilder.CreateIndex(
                name: "ix_platform_pricing_rules_platform_account_id_category_id",
                table: "platform_pricing_rules",
                columns: new[] { "platform_account_id", "category_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_platform_pricing_rules_platform_account_id_default",
                table: "platform_pricing_rules",
                column: "platform_account_id",
                unique: true,
                filter: "category_id IS NULL");

            migrationBuilder.AddForeignKey(
                name: "fk_platform_accounts_warehouses_warehouse_id",
                table: "platform_accounts",
                column: "warehouse_id",
                principalTable: "warehouses",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_sales_platform_accounts_platform_account_id",
                table: "sales",
                column: "platform_account_id",
                principalTable: "platform_accounts",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_platform_accounts_warehouses_warehouse_id",
                table: "platform_accounts");

            migrationBuilder.DropForeignKey(
                name: "fk_sales_platform_accounts_platform_account_id",
                table: "sales");

            migrationBuilder.DropTable(
                name: "platform_pricing_rules");

            migrationBuilder.DropIndex(
                name: "ix_sales_platform_account_id",
                table: "sales");

            migrationBuilder.DropIndex(
                name: "ix_product_platforms_product_id_platform_account_id",
                table: "product_platforms");

            migrationBuilder.DropIndex(
                name: "ix_platform_accounts_warehouse_id",
                table: "platform_accounts");

            migrationBuilder.DropColumn(
                name: "platform_account_id",
                table: "sales");

            migrationBuilder.DropColumn(
                name: "listing_url",
                table: "product_platforms");

            migrationBuilder.DropColumn(
                name: "price_mode",
                table: "product_platforms");

            migrationBuilder.DropColumn(
                name: "stock_limit",
                table: "product_platforms");

            migrationBuilder.DropColumn(
                name: "fixed_cost",
                table: "platform_accounts");

            migrationBuilder.DropColumn(
                name: "price_rounding",
                table: "platform_accounts");

            migrationBuilder.DropColumn(
                name: "seller_legal_name",
                table: "platform_accounts");

            migrationBuilder.DropColumn(
                name: "seller_ruc",
                table: "platform_accounts");

            migrationBuilder.DropColumn(
                name: "warehouse_id",
                table: "platform_accounts");

            migrationBuilder.DropColumn(
                name: "created_by_user_id",
                table: "executions");

            migrationBuilder.DropColumn(
                name: "updated_by_user_id",
                table: "executions");

            migrationBuilder.CreateIndex(
                name: "ix_product_platforms_product_id",
                table: "product_platforms",
                column: "product_id");
        }
    }
}
