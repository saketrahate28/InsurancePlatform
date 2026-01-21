using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace InsurancePlatform.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddContractAndBillingModules : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BILLING_ACCOUNTS",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    master_contract_id = table.Column<int>(type: "integer", nullable: false),
                    contract_id = table.Column<int>(type: "integer", nullable: false),
                    currency_id = table.Column<int>(type: "integer", nullable: false),
                    account_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    billing_account_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    billing_cycle = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    outstanding_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    total_billed_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updated_by = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_billing_accounts", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "CONTRACTS",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    contract_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    contract_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    effective_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    expiry_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    country_id = table.Column<int>(type: "integer", nullable: false),
                    currency_id = table.Column<int>(type: "integer", nullable: false),
                    master_contract_id = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_contracts", x => x.id);
                    table.ForeignKey(
                        name: "fk_contracts_contracts_master_contract_id",
                        column: x => x.master_contract_id,
                        principalTable: "CONTRACTS",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BILLING_INSTALLMENTS",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    billing_account_id = table.Column<int>(type: "integer", nullable: false),
                    endorsement_id = table.Column<int>(type: "integer", nullable: false),
                    installment_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    contract_id = table.Column<int>(type: "integer", nullable: false),
                    member_id = table.Column<int>(type: "integer", nullable: false),
                    product_id = table.Column<int>(type: "integer", nullable: false),
                    amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    due_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    tax = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updated_by = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_billing_installments", x => x.id);
                    table.ForeignKey(
                        name: "fk_billing_installments_billing_accounts_billing_account_id",
                        column: x => x.billing_account_id,
                        principalTable: "BILLING_ACCOUNTS",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "INVOICES",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    billing_account_id = table.Column<int>(type: "integer", nullable: false),
                    invoice_number = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    tax = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    cancelled_on = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    cancelled_reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updated_by = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_invoices", x => x.id);
                    table.ForeignKey(
                        name: "fk_invoices_billing_accounts_billing_account_id",
                        column: x => x.billing_account_id,
                        principalTable: "BILLING_ACCOUNTS",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CONTRACT_BROKERS",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    broker_id = table.Column<int>(type: "integer", nullable: false),
                    contract_id = table.Column<int>(type: "integer", nullable: false),
                    commission_rate = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_contract_brokers", x => x.id);
                    table.ForeignKey(
                        name: "fk_contract_brokers_contracts_contract_id",
                        column: x => x.contract_id,
                        principalTable: "CONTRACTS",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CONTRACT_CATEGORIES",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    master_contract_id = table.Column<int>(type: "integer", nullable: false),
                    category_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    product_id = table.Column<int>(type: "integer", nullable: false),
                    category_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_contract_categories", x => x.id);
                    table.ForeignKey(
                        name: "fk_contract_categories_contracts_master_contract_id",
                        column: x => x.master_contract_id,
                        principalTable: "CONTRACTS",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ENDORSEMENTS",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    contract_id = table.Column<int>(type: "integer", nullable: false),
                    endorsement_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    effective_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_endorsements", x => x.id);
                    table.ForeignKey(
                        name: "fk_endorsements_contracts_contract_id",
                        column: x => x.contract_id,
                        principalTable: "CONTRACTS",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "INVOICE_INSTALLMENTS",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    invoice_id = table.Column<int>(type: "integer", nullable: false),
                    billing_installment_id = table.Column<int>(type: "integer", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updated_by = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_invoice_installments", x => x.id);
                    table.ForeignKey(
                        name: "fk_invoice_installments_billing_installments_billing_installme",
                        column: x => x.billing_installment_id,
                        principalTable: "BILLING_INSTALLMENTS",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_invoice_installments_invoices_invoice_id",
                        column: x => x.invoice_id,
                        principalTable: "INVOICES",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PAYMENTS",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    billing_account_id = table.Column<int>(type: "integer", nullable: false),
                    invoice_id = table.Column<int>(type: "integer", nullable: false),
                    amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    payment_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    mode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    reference_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updated_by = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_payments", x => x.id);
                    table.ForeignKey(
                        name: "fk_payments_billing_accounts_billing_account_id",
                        column: x => x.billing_account_id,
                        principalTable: "BILLING_ACCOUNTS",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_payments_invoices_invoice_id",
                        column: x => x.invoice_id,
                        principalTable: "INVOICES",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CONTRACT_MEMBER_ENROLLMENTS",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    contract_id = table.Column<int>(type: "integer", nullable: false),
                    contract_category_id = table.Column<int>(type: "integer", nullable: false),
                    member_id = table.Column<int>(type: "integer", nullable: false),
                    effective_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    cancellation_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    last_endorsement_id = table.Column<int>(type: "integer", nullable: true),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_contract_member_enrollments", x => x.id);
                    table.ForeignKey(
                        name: "fk_contract_member_enrollments_contract_categories_contract_ca",
                        column: x => x.contract_category_id,
                        principalTable: "CONTRACT_CATEGORIES",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_contract_member_enrollments_contracts_contract_id",
                        column: x => x.contract_id,
                        principalTable: "CONTRACTS",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MEMBERS_ENDORSEMENTS",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    endorsement_id = table.Column<int>(type: "integer", nullable: false),
                    member_id = table.Column<int>(type: "integer", nullable: false),
                    contract_id = table.Column<int>(type: "integer", nullable: false),
                    contract_category_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_members_endorsements", x => x.id);
                    table.ForeignKey(
                        name: "fk_members_endorsements_endorsements_endorsement_id",
                        column: x => x.endorsement_id,
                        principalTable: "ENDORSEMENTS",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MEMBER_PREMIUM_ENDORSEMENTS",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    endorsement_id = table.Column<int>(type: "integer", nullable: false),
                    member_id = table.Column<int>(type: "integer", nullable: false),
                    product_id = table.Column<int>(type: "integer", nullable: false),
                    fob_id = table.Column<int>(type: "integer", nullable: false),
                    product_premium = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    over_premium_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    total_premium_amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_member_premium_endorsements", x => x.id);
                    table.ForeignKey(
                        name: "fk_member_premium_endorsements_members_endorsements_endorsemen",
                        column: x => x.endorsement_id,
                        principalTable: "MEMBERS_ENDORSEMENTS",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_billing_accounts_account_number",
                table: "BILLING_ACCOUNTS",
                column: "account_number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_billing_accounts_contract_id",
                table: "BILLING_ACCOUNTS",
                column: "contract_id");

            migrationBuilder.CreateIndex(
                name: "ix_billing_accounts_currency_id",
                table: "BILLING_ACCOUNTS",
                column: "currency_id");

            migrationBuilder.CreateIndex(
                name: "ix_billing_accounts_master_contract_id",
                table: "BILLING_ACCOUNTS",
                column: "master_contract_id");

            migrationBuilder.CreateIndex(
                name: "ix_billing_installments_billing_account_id",
                table: "BILLING_INSTALLMENTS",
                column: "billing_account_id");

            migrationBuilder.CreateIndex(
                name: "ix_billing_installments_contract_id",
                table: "BILLING_INSTALLMENTS",
                column: "contract_id");

            migrationBuilder.CreateIndex(
                name: "ix_billing_installments_endorsement_id",
                table: "BILLING_INSTALLMENTS",
                column: "endorsement_id");

            migrationBuilder.CreateIndex(
                name: "ix_billing_installments_member_id",
                table: "BILLING_INSTALLMENTS",
                column: "member_id");

            migrationBuilder.CreateIndex(
                name: "ix_billing_installments_product_id",
                table: "BILLING_INSTALLMENTS",
                column: "product_id");

            migrationBuilder.CreateIndex(
                name: "ix_contract_brokers_broker_id",
                table: "CONTRACT_BROKERS",
                column: "broker_id");

            migrationBuilder.CreateIndex(
                name: "ix_contract_brokers_contract_id",
                table: "CONTRACT_BROKERS",
                column: "contract_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_contract_categories_master_contract_id",
                table: "CONTRACT_CATEGORIES",
                column: "master_contract_id");

            migrationBuilder.CreateIndex(
                name: "ix_contract_categories_master_contract_id_category_code",
                table: "CONTRACT_CATEGORIES",
                columns: new[] { "master_contract_id", "category_code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_contract_categories_product_id",
                table: "CONTRACT_CATEGORIES",
                column: "product_id");

            migrationBuilder.CreateIndex(
                name: "ix_contract_member_enrollments_contract_category_id",
                table: "CONTRACT_MEMBER_ENROLLMENTS",
                column: "contract_category_id");

            migrationBuilder.CreateIndex(
                name: "ix_contract_member_enrollments_contract_id",
                table: "CONTRACT_MEMBER_ENROLLMENTS",
                column: "contract_id");

            migrationBuilder.CreateIndex(
                name: "ix_contract_member_enrollments_last_endorsement_id",
                table: "CONTRACT_MEMBER_ENROLLMENTS",
                column: "last_endorsement_id");

            migrationBuilder.CreateIndex(
                name: "ix_contract_member_enrollments_member_id",
                table: "CONTRACT_MEMBER_ENROLLMENTS",
                column: "member_id");

            migrationBuilder.CreateIndex(
                name: "ix_contracts_contract_number",
                table: "CONTRACTS",
                column: "contract_number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_contracts_country_id",
                table: "CONTRACTS",
                column: "country_id");

            migrationBuilder.CreateIndex(
                name: "ix_contracts_currency_id",
                table: "CONTRACTS",
                column: "currency_id");

            migrationBuilder.CreateIndex(
                name: "ix_contracts_master_contract_id",
                table: "CONTRACTS",
                column: "master_contract_id");

            migrationBuilder.CreateIndex(
                name: "ix_endorsements_contract_id",
                table: "ENDORSEMENTS",
                column: "contract_id");

            migrationBuilder.CreateIndex(
                name: "ix_endorsements_is_active",
                table: "ENDORSEMENTS",
                column: "is_active");

            migrationBuilder.CreateIndex(
                name: "ix_invoice_installments_billing_installment_id",
                table: "INVOICE_INSTALLMENTS",
                column: "billing_installment_id");

            migrationBuilder.CreateIndex(
                name: "ix_invoice_installments_invoice_id",
                table: "INVOICE_INSTALLMENTS",
                column: "invoice_id");

            migrationBuilder.CreateIndex(
                name: "ix_invoices_billing_account_id",
                table: "INVOICES",
                column: "billing_account_id");

            migrationBuilder.CreateIndex(
                name: "ix_invoices_invoice_number",
                table: "INVOICES",
                column: "invoice_number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_member_premium_endorsements_endorsement_id",
                table: "MEMBER_PREMIUM_ENDORSEMENTS",
                column: "endorsement_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_member_premium_endorsements_fob_id",
                table: "MEMBER_PREMIUM_ENDORSEMENTS",
                column: "fob_id");

            migrationBuilder.CreateIndex(
                name: "ix_member_premium_endorsements_member_id",
                table: "MEMBER_PREMIUM_ENDORSEMENTS",
                column: "member_id");

            migrationBuilder.CreateIndex(
                name: "ix_member_premium_endorsements_product_id",
                table: "MEMBER_PREMIUM_ENDORSEMENTS",
                column: "product_id");

            migrationBuilder.CreateIndex(
                name: "ix_members_endorsements_contract_category_id",
                table: "MEMBERS_ENDORSEMENTS",
                column: "contract_category_id");

            migrationBuilder.CreateIndex(
                name: "ix_members_endorsements_contract_id",
                table: "MEMBERS_ENDORSEMENTS",
                column: "contract_id");

            migrationBuilder.CreateIndex(
                name: "ix_members_endorsements_endorsement_id",
                table: "MEMBERS_ENDORSEMENTS",
                column: "endorsement_id");

            migrationBuilder.CreateIndex(
                name: "ix_members_endorsements_member_id",
                table: "MEMBERS_ENDORSEMENTS",
                column: "member_id");

            migrationBuilder.CreateIndex(
                name: "ix_payments_billing_account_id",
                table: "PAYMENTS",
                column: "billing_account_id");

            migrationBuilder.CreateIndex(
                name: "ix_payments_invoice_id",
                table: "PAYMENTS",
                column: "invoice_id");

            migrationBuilder.CreateIndex(
                name: "ix_payments_reference_number",
                table: "PAYMENTS",
                column: "reference_number");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CONTRACT_BROKERS");

            migrationBuilder.DropTable(
                name: "CONTRACT_MEMBER_ENROLLMENTS");

            migrationBuilder.DropTable(
                name: "INVOICE_INSTALLMENTS");

            migrationBuilder.DropTable(
                name: "MEMBER_PREMIUM_ENDORSEMENTS");

            migrationBuilder.DropTable(
                name: "PAYMENTS");

            migrationBuilder.DropTable(
                name: "CONTRACT_CATEGORIES");

            migrationBuilder.DropTable(
                name: "BILLING_INSTALLMENTS");

            migrationBuilder.DropTable(
                name: "MEMBERS_ENDORSEMENTS");

            migrationBuilder.DropTable(
                name: "INVOICES");

            migrationBuilder.DropTable(
                name: "ENDORSEMENTS");

            migrationBuilder.DropTable(
                name: "BILLING_ACCOUNTS");

            migrationBuilder.DropTable(
                name: "CONTRACTS");
        }
    }
}
