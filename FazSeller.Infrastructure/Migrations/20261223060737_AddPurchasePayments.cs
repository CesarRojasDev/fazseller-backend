using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace FazSeller.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPurchasePayments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_purchases_company_id_supplier_id_document_type_document_num",
                table: "purchases");

            migrationBuilder.CreateTable(
                name: "purchase_payments",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    purchase_id = table.Column<long>(type: "bigint", nullable: false),
                    method = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    payment_date = table.Column<DateOnly>(type: "date", nullable: false),
                    operation_number = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_purchase_payments", x => x.id);
                    table.ForeignKey(
                        name: "fk_purchase_payments_purchases_purchase_id",
                        column: x => x.purchase_id,
                        principalTable: "purchases",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_purchases_company_id_supplier_id_document_type_document_num",
                table: "purchases",
                columns: new[] { "company_id", "supplier_id", "document_type", "document_number" },
                unique: true,
                filter: "document_number IS NOT NULL AND status <> 'Cancelled'");

            migrationBuilder.CreateIndex(
                name: "ix_purchase_payments_purchase_id",
                table: "purchase_payments",
                column: "purchase_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "purchase_payments");

            migrationBuilder.DropIndex(
                name: "ix_purchases_company_id_supplier_id_document_type_document_num",
                table: "purchases");

            migrationBuilder.CreateIndex(
                name: "ix_purchases_company_id_supplier_id_document_type_document_num",
                table: "purchases",
                columns: new[] { "company_id", "supplier_id", "document_type", "document_number" },
                unique: true,
                filter: "document_number IS NOT NULL");
        }
    }
}
