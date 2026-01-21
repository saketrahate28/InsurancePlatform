using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace InsurancePlatform.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddMemberModuleWithEnums : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BROKER_INFOS",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    broker_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    organisation_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    email = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    contact_number = table.Column<long>(type: "bigint", nullable: false),
                    address = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    organisation_contact_number = table.Column<long>(type: "bigint", nullable: false),
                    organisation_email = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    license_number = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    issued_by = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    license_expiry_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_broker_infos", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "COUNTRIES",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    country_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    country_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_countries", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "FOBS",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    fob_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    fob_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_fobs", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "MEMBERS",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    employee_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    first_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    last_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    date_of_birth = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    nationality = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    gender = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    marital_status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    dependent_relationship_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    primary_member_id = table.Column<int>(type: "integer", nullable: true),
                    designation = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updated_by = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_members", x => x.id);
                    table.ForeignKey(
                        name: "fk_members_members_primary_member_id",
                        column: x => x.primary_member_id,
                        principalTable: "MEMBERS",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PRODUCTS",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    country_id = table.Column<int>(type: "integer", nullable: false),
                    currency_id = table.Column<int>(type: "integer", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deleted_by = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_products", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "CURRENCIES",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    country_id = table.Column<int>(type: "integer", nullable: false),
                    currency_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    currency_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_currencies", x => x.id);
                    table.ForeignKey(
                        name: "fk_currencies_countries_country_id",
                        column: x => x.country_id,
                        principalTable: "COUNTRIES",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ORGANIZATIONS",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    organization_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    country_id = table.Column<int>(type: "integer", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_organizations", x => x.id);
                    table.ForeignKey(
                        name: "fk_organizations_countries_country_id",
                        column: x => x.country_id,
                        principalTable: "COUNTRIES",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TAXES",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    country_id = table.Column<int>(type: "integer", nullable: false),
                    tax_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    tax_value = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_taxes", x => x.id);
                    table.ForeignKey(
                        name: "fk_taxes_countries_country_id",
                        column: x => x.country_id,
                        principalTable: "COUNTRIES",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MEMBER_ADDRESSES",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    member_id = table.Column<int>(type: "integer", nullable: false),
                    work_location = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    state_name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    postal_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    address_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    address_line1 = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    address_line2 = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    address_line3 = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_member_addresses", x => x.id);
                    table.ForeignKey(
                        name: "fk_member_addresses_members_member_id",
                        column: x => x.member_id,
                        principalTable: "MEMBERS",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MEMBER_CONTACTS",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    member_id = table.Column<int>(type: "integer", nullable: false),
                    country_calling_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    phone_number = table.Column<long>(type: "bigint", nullable: false),
                    email = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    emergency_contact = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_member_contacts", x => x.id);
                    table.ForeignKey(
                        name: "fk_member_contacts_members_member_id",
                        column: x => x.member_id,
                        principalTable: "MEMBERS",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MEMBER_IDENTITIES",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    member_id = table.Column<int>(type: "integer", nullable: false),
                    identity_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    identity_value = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    issue_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    expiry_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    is_verified = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_member_identities", x => x.id);
                    table.ForeignKey(
                        name: "fk_member_identities_members_member_id",
                        column: x => x.member_id,
                        principalTable: "MEMBERS",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MEMBER_OVER_PREMIUMS",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    member_id = table.Column<int>(type: "integer", nullable: false),
                    fob_id = table.Column<int>(type: "integer", nullable: false),
                    reason = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    value_in_percent = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_by = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    updated_by = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_member_over_premiums", x => x.id);
                    table.ForeignKey(
                        name: "fk_member_over_premiums_members_member_id",
                        column: x => x.member_id,
                        principalTable: "MEMBERS",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PRODUCT_BROKER_COMMISSIONS",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    product_id = table.Column<int>(type: "integer", nullable: false),
                    broker_id = table.Column<int>(type: "integer", nullable: false),
                    commission_pct = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_product_broker_commissions", x => x.id);
                    table.ForeignKey(
                        name: "fk_product_broker_commissions_broker_infos_broker_id",
                        column: x => x.broker_id,
                        principalTable: "BROKER_INFOS",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_product_broker_commissions_products_product_id",
                        column: x => x.product_id,
                        principalTable: "PRODUCTS",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PRODUCT_FOBS",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    product_id = table.Column<int>(type: "integer", nullable: false),
                    fob_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_product_fobs", x => x.id);
                    table.ForeignKey(
                        name: "fk_product_fobs_products_product_id",
                        column: x => x.product_id,
                        principalTable: "PRODUCTS",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PRODUCT_LIMITS",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    product_id = table.Column<int>(type: "integer", nullable: false),
                    claims_limit = table.Column<int>(type: "integer", nullable: false),
                    annual_limit = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    room_rent_limit = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_product_limits", x => x.id);
                    table.ForeignKey(
                        name: "fk_product_limits_products_product_id",
                        column: x => x.product_id,
                        principalTable: "PRODUCTS",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BILLING_FEES",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    fee_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    calculation_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    fee_value = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    country_id = table.Column<int>(type: "integer", nullable: false),
                    organization_id = table.Column<int>(type: "integer", nullable: false),
                    currency_id = table.Column<int>(type: "integer", nullable: false),
                    effective_from = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    effective_to = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_billing_fees", x => x.id);
                    table.ForeignKey(
                        name: "fk_billing_fees_countries_country_id",
                        column: x => x.country_id,
                        principalTable: "COUNTRIES",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_billing_fees_currencies_currency_id",
                        column: x => x.currency_id,
                        principalTable: "CURRENCIES",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_billing_fees_organizations_organization_id",
                        column: x => x.organization_id,
                        principalTable: "ORGANIZATIONS",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BENEFIT_OPTIONS",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    product_fob_id = table.Column<int>(type: "integer", nullable: false),
                    code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    cost = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_benefit_options", x => x.id);
                    table.ForeignKey(
                        name: "fk_benefit_options_product_fo_bs_product_fob_id",
                        column: x => x.product_fob_id,
                        principalTable: "PRODUCT_FOBS",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PRODUCT_FOB_ELIGIBILITIES",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    product_fob_id = table.Column<int>(type: "integer", nullable: false),
                    gender = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    parity = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    is_eligible = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_product_fob_eligibilities", x => x.id);
                    table.ForeignKey(
                        name: "fk_product_fob_eligibilities_product_fobs_product_fob_id",
                        column: x => x.product_fob_id,
                        principalTable: "PRODUCT_FOBS",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PRODUCT_FOB_RATES",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    product_fob_id = table.Column<int>(type: "integer", nullable: false),
                    age_min = table.Column<int>(type: "integer", nullable: false),
                    age_max = table.Column<int>(type: "integer", nullable: false),
                    gender = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    parity = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_product_fob_rates", x => x.id);
                    table.CheckConstraint("CK_ProductFOBRate_AgeRange", "age_min < age_max");
                    table.ForeignKey(
                        name: "fk_product_fob_rates_product_fobs_product_fob_id",
                        column: x => x.product_fob_id,
                        principalTable: "PRODUCT_FOBS",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_benefit_options_product_fob_id",
                table: "BENEFIT_OPTIONS",
                column: "product_fob_id");

            migrationBuilder.CreateIndex(
                name: "ix_billing_fees_country_id",
                table: "BILLING_FEES",
                column: "country_id");

            migrationBuilder.CreateIndex(
                name: "ix_billing_fees_currency_id",
                table: "BILLING_FEES",
                column: "currency_id");

            migrationBuilder.CreateIndex(
                name: "ix_billing_fees_organization_id",
                table: "BILLING_FEES",
                column: "organization_id");

            migrationBuilder.CreateIndex(
                name: "ix_broker_infos_email",
                table: "BROKER_INFOS",
                column: "email");

            migrationBuilder.CreateIndex(
                name: "ix_broker_infos_is_active",
                table: "BROKER_INFOS",
                column: "is_active");

            migrationBuilder.CreateIndex(
                name: "ix_broker_infos_license_number",
                table: "BROKER_INFOS",
                column: "license_number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_countries_country_code",
                table: "COUNTRIES",
                column: "country_code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_currencies_country_id",
                table: "CURRENCIES",
                column: "country_id");

            migrationBuilder.CreateIndex(
                name: "ix_currencies_currency_code",
                table: "CURRENCIES",
                column: "currency_code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_fobs_fob_code",
                table: "FOBS",
                column: "fob_code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_fobs_is_active",
                table: "FOBS",
                column: "is_active");

            migrationBuilder.CreateIndex(
                name: "ix_member_addresses_member_id",
                table: "MEMBER_ADDRESSES",
                column: "member_id");

            migrationBuilder.CreateIndex(
                name: "ix_member_contacts_email",
                table: "MEMBER_CONTACTS",
                column: "email");

            migrationBuilder.CreateIndex(
                name: "ix_member_contacts_member_id",
                table: "MEMBER_CONTACTS",
                column: "member_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_member_identities_identity_type_identity_value",
                table: "MEMBER_IDENTITIES",
                columns: new[] { "identity_type", "identity_value" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_member_identities_member_id",
                table: "MEMBER_IDENTITIES",
                column: "member_id");

            migrationBuilder.CreateIndex(
                name: "ix_member_over_premiums_fob_id",
                table: "MEMBER_OVER_PREMIUMS",
                column: "fob_id");

            migrationBuilder.CreateIndex(
                name: "ix_member_over_premiums_is_active",
                table: "MEMBER_OVER_PREMIUMS",
                column: "is_active");

            migrationBuilder.CreateIndex(
                name: "ix_member_over_premiums_member_id",
                table: "MEMBER_OVER_PREMIUMS",
                column: "member_id");

            migrationBuilder.CreateIndex(
                name: "ix_members_employee_id",
                table: "MEMBERS",
                column: "employee_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_members_is_active",
                table: "MEMBERS",
                column: "is_active");

            migrationBuilder.CreateIndex(
                name: "ix_members_primary_member_id",
                table: "MEMBERS",
                column: "primary_member_id");

            migrationBuilder.CreateIndex(
                name: "ix_organizations_country_id",
                table: "ORGANIZATIONS",
                column: "country_id");

            migrationBuilder.CreateIndex(
                name: "ix_organizations_organization_code",
                table: "ORGANIZATIONS",
                column: "organization_code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_product_broker_commissions_broker_id",
                table: "PRODUCT_BROKER_COMMISSIONS",
                column: "broker_id");

            migrationBuilder.CreateIndex(
                name: "ix_product_broker_commissions_is_active",
                table: "PRODUCT_BROKER_COMMISSIONS",
                column: "is_active");

            migrationBuilder.CreateIndex(
                name: "ix_product_broker_commissions_product_id",
                table: "PRODUCT_BROKER_COMMISSIONS",
                column: "product_id");

            migrationBuilder.CreateIndex(
                name: "ix_product_fob_eligibilities_product_fob_id",
                table: "PRODUCT_FOB_ELIGIBILITIES",
                column: "product_fob_id");

            migrationBuilder.CreateIndex(
                name: "ix_product_fob_rates_product_fob_id",
                table: "PRODUCT_FOB_RATES",
                column: "product_fob_id");

            migrationBuilder.CreateIndex(
                name: "ix_product_fobs_fob_id",
                table: "PRODUCT_FOBS",
                column: "fob_id");

            migrationBuilder.CreateIndex(
                name: "ix_product_fobs_product_id",
                table: "PRODUCT_FOBS",
                column: "product_id");

            migrationBuilder.CreateIndex(
                name: "ix_product_fobs_product_id_fob_id",
                table: "PRODUCT_FOBS",
                columns: new[] { "product_id", "fob_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_product_limits_product_id",
                table: "PRODUCT_LIMITS",
                column: "product_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_products_country_id",
                table: "PRODUCTS",
                column: "country_id");

            migrationBuilder.CreateIndex(
                name: "ix_products_currency_id",
                table: "PRODUCTS",
                column: "currency_id");

            migrationBuilder.CreateIndex(
                name: "ix_products_is_active",
                table: "PRODUCTS",
                column: "is_active");

            migrationBuilder.CreateIndex(
                name: "ix_products_status",
                table: "PRODUCTS",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "ix_taxes_country_id",
                table: "TAXES",
                column: "country_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BENEFIT_OPTIONS");

            migrationBuilder.DropTable(
                name: "BILLING_FEES");

            migrationBuilder.DropTable(
                name: "FOBS");

            migrationBuilder.DropTable(
                name: "MEMBER_ADDRESSES");

            migrationBuilder.DropTable(
                name: "MEMBER_CONTACTS");

            migrationBuilder.DropTable(
                name: "MEMBER_IDENTITIES");

            migrationBuilder.DropTable(
                name: "MEMBER_OVER_PREMIUMS");

            migrationBuilder.DropTable(
                name: "PRODUCT_BROKER_COMMISSIONS");

            migrationBuilder.DropTable(
                name: "PRODUCT_FOB_ELIGIBILITIES");

            migrationBuilder.DropTable(
                name: "PRODUCT_FOB_RATES");

            migrationBuilder.DropTable(
                name: "PRODUCT_LIMITS");

            migrationBuilder.DropTable(
                name: "TAXES");

            migrationBuilder.DropTable(
                name: "CURRENCIES");

            migrationBuilder.DropTable(
                name: "ORGANIZATIONS");

            migrationBuilder.DropTable(
                name: "MEMBERS");

            migrationBuilder.DropTable(
                name: "BROKER_INFOS");

            migrationBuilder.DropTable(
                name: "PRODUCT_FOBS");

            migrationBuilder.DropTable(
                name: "COUNTRIES");

            migrationBuilder.DropTable(
                name: "PRODUCTS");
        }
    }
}
