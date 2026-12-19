using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FazSeller.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CompraConIgv : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "document_number",
                table: "purchases",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "discount",
                table: "purchases",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "document_type",
                table: "purchases",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "igv",
                table: "purchases",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "igv_mode",
                table: "purchases",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "notes",
                table: "purchases",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "purchase_date",
                table: "purchases",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.AddColumn<decimal>(
                name: "subtotal",
                table: "purchases",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "taxable_base",
                table: "purchases",
                type: "numeric(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AlterColumn<decimal>(
                name: "unit_cost",
                table: "purchase_items",
                type: "numeric(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric");

            migrationBuilder.CreateIndex(
                name: "ix_purchases_company_id_supplier_id_document_type_document_num",
                table: "purchases",
                columns: new[] { "company_id", "supplier_id", "document_type", "document_number" },
                unique: true,
                filter: "document_number IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_purchases_company_id_supplier_id_document_type_document_num",
                table: "purchases");

            migrationBuilder.DropColumn(
                name: "discount",
                table: "purchases");

            migrationBuilder.DropColumn(
                name: "document_type",
                table: "purchases");

            migrationBuilder.DropColumn(
                name: "igv",
                table: "purchases");

            migrationBuilder.DropColumn(
                name: "igv_mode",
                table: "purchases");

            migrationBuilder.DropColumn(
                name: "notes",
                table: "purchases");

            migrationBuilder.DropColumn(
                name: "purchase_date",
                table: "purchases");

            migrationBuilder.DropColumn(
                name: "subtotal",
                table: "purchases");

            migrationBuilder.DropColumn(
                name: "taxable_base",
                table: "purchases");

            migrationBuilder.AlterColumn<string>(
                name: "document_number",
                table: "purchases",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<decimal>(
                name: "unit_cost",
                table: "purchase_items",
                type: "numeric",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)");
        }
    }
}
