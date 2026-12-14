using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FazSeller.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdatePlanAndSubscriptionModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "price",
                table: "plans",
                newName: "yearly_price");

            migrationBuilder.RenameColumn(
                name: "has_excel_import",
                table: "plans",
                newName: "has_priority_support");

            migrationBuilder.AddColumn<int>(
                name: "billing_cycle",
                table: "subscriptions",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "current_period_end",
                table: "subscriptions",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "customization",
                table: "plans",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "excel_import",
                table: "plans",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "has_bulk_generation",
                table: "plans",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "has_invoicing",
                table: "plans",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "max_catalogs_per_month",
                table: "plans",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "max_sales_per_month",
                table: "plans",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "monthly_price",
                table: "plans",
                type: "numeric",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "templates",
                table: "plans",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<DateTime>(
                name: "paid_at",
                table: "payments",
                type: "timestamp with time zone",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone");

            migrationBuilder.AddColumn<int>(
                name: "billing_cycle",
                table: "payments",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "currency",
                table: "payments",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "failure_reason",
                table: "payments",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "period_end",
                table: "payments",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "period_start",
                table: "payments",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateIndex(
                name: "ix_payments_company_id",
                table: "payments",
                column: "company_id");

            migrationBuilder.AddForeignKey(
                name: "fk_payments_companies_company_id",
                table: "payments",
                column: "company_id",
                principalTable: "companies",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_payments_companies_company_id",
                table: "payments");

            migrationBuilder.DropIndex(
                name: "ix_payments_company_id",
                table: "payments");

            migrationBuilder.DropColumn(
                name: "billing_cycle",
                table: "subscriptions");

            migrationBuilder.DropColumn(
                name: "current_period_end",
                table: "subscriptions");

            migrationBuilder.DropColumn(
                name: "customization",
                table: "plans");

            migrationBuilder.DropColumn(
                name: "excel_import",
                table: "plans");

            migrationBuilder.DropColumn(
                name: "has_bulk_generation",
                table: "plans");

            migrationBuilder.DropColumn(
                name: "has_invoicing",
                table: "plans");

            migrationBuilder.DropColumn(
                name: "max_catalogs_per_month",
                table: "plans");

            migrationBuilder.DropColumn(
                name: "max_sales_per_month",
                table: "plans");

            migrationBuilder.DropColumn(
                name: "monthly_price",
                table: "plans");

            migrationBuilder.DropColumn(
                name: "templates",
                table: "plans");

            migrationBuilder.DropColumn(
                name: "billing_cycle",
                table: "payments");

            migrationBuilder.DropColumn(
                name: "currency",
                table: "payments");

            migrationBuilder.DropColumn(
                name: "failure_reason",
                table: "payments");

            migrationBuilder.DropColumn(
                name: "period_end",
                table: "payments");

            migrationBuilder.DropColumn(
                name: "period_start",
                table: "payments");

            migrationBuilder.RenameColumn(
                name: "yearly_price",
                table: "plans",
                newName: "price");

            migrationBuilder.RenameColumn(
                name: "has_priority_support",
                table: "plans",
                newName: "has_excel_import");

            migrationBuilder.AlterColumn<DateTime>(
                name: "paid_at",
                table: "payments",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "timestamp with time zone",
                oldNullable: true);
        }
    }
}
