using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace PresupuestoMaestro.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialPostgresSnakeCase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "admindb");

            migrationBuilder.CreateTable(
                name: "cuentas",
                schema: "admindb",
                columns: table => new
                {
                    account_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    account_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    account_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    nature = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    level = table.Column<int>(type: "integer", nullable: false),
                    parent_account_id = table.Column<int>(type: "integer", nullable: true),
                    created_by = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    last_modified_by = table.Column<string>(type: "text", nullable: true),
                    last_modified_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_cuentas", x => x.account_id);
                    table.ForeignKey(
                        name: "fk_cuentas_cuentas_parent_account_id",
                        column: x => x.parent_account_id,
                        principalSchema: "admindb",
                        principalTable: "cuentas",
                        principalColumn: "account_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "departamentos",
                schema: "admindb",
                columns: table => new
                {
                    department_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    department_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    department_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    manager = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    created_by = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    last_modified_by = table.Column<string>(type: "text", nullable: true),
                    last_modified_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_departamentos", x => x.department_id);
                });

            migrationBuilder.CreateTable(
                name: "notifications",
                schema: "admindb",
                columns: table => new
                {
                    notification_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    recipient = table.Column<string>(type: "text", nullable: false),
                    master_budget_id = table.Column<int>(type: "integer", nullable: true),
                    type = table.Column<string>(type: "text", nullable: false),
                    message = table.Column<string>(type: "text", nullable: false),
                    is_read = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_notifications", x => x.notification_id);
                });

            migrationBuilder.CreateTable(
                name: "centros_costo",
                schema: "admindb",
                columns: table => new
                {
                    cost_center_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    cost_center_code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    cost_center_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    department_id = table.Column<int>(type: "integer", nullable: false),
                    created_by = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    last_modified_by = table.Column<string>(type: "text", nullable: true),
                    last_modified_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_centros_costo", x => x.cost_center_id);
                    table.ForeignKey(
                        name: "fk_centros_costo_departamentos_department_id",
                        column: x => x.department_id,
                        principalSchema: "admindb",
                        principalTable: "departamentos",
                        principalColumn: "department_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "presupuesto_maestro",
                schema: "admindb",
                columns: table => new
                {
                    master_budget_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    fiscal_year = table.Column<int>(type: "integer", nullable: false),
                    account_id = table.Column<int>(type: "integer", nullable: false),
                    department_id = table.Column<int>(type: "integer", nullable: false),
                    cost_center_id = table.Column<int>(type: "integer", nullable: false),
                    annual_budget = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    approved_by = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    approved_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    approval_comments = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    created_by = table.Column<string>(type: "text", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    last_modified_by = table.Column<string>(type: "text", nullable: true),
                    last_modified_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_presupuesto_maestro", x => x.master_budget_id);
                    table.ForeignKey(
                        name: "fk_presupuesto_maestro_centros_costo_cost_center_id",
                        column: x => x.cost_center_id,
                        principalSchema: "admindb",
                        principalTable: "centros_costo",
                        principalColumn: "cost_center_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_presupuesto_maestro_cuentas_account_id",
                        column: x => x.account_id,
                        principalSchema: "admindb",
                        principalTable: "cuentas",
                        principalColumn: "account_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_presupuesto_maestro_departamentos_department_id",
                        column: x => x.department_id,
                        principalSchema: "admindb",
                        principalTable: "departamentos",
                        principalColumn: "department_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "budget_status_history",
                schema: "admindb",
                columns: table => new
                {
                    budget_status_history_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    master_budget_id = table.Column<int>(type: "integer", nullable: false),
                    from_status = table.Column<string>(type: "text", nullable: false),
                    to_status = table.Column<string>(type: "text", nullable: false),
                    changed_by = table.Column<string>(type: "text", nullable: false),
                    changed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    comments = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_budget_status_history", x => x.budget_status_history_id);
                    table.ForeignKey(
                        name: "fk_budget_status_history_presupuesto_maestro_master_budget_id",
                        column: x => x.master_budget_id,
                        principalSchema: "admindb",
                        principalTable: "presupuesto_maestro",
                        principalColumn: "master_budget_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "presupuesto_detalle",
                schema: "admindb",
                columns: table => new
                {
                    budget_detail_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    master_budget_id = table.Column<int>(type: "integer", nullable: false),
                    month = table.Column<int>(type: "integer", nullable: false),
                    monthly_amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    notes = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_presupuesto_detalle", x => x.budget_detail_id);
                    table.ForeignKey(
                        name: "fk_presupuesto_detalle_presupuesto_maestro_master_budget_id",
                        column: x => x.master_budget_id,
                        principalSchema: "admindb",
                        principalTable: "presupuesto_maestro",
                        principalColumn: "master_budget_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_budget_status_history_master_budget_id",
                schema: "admindb",
                table: "budget_status_history",
                column: "master_budget_id");

            migrationBuilder.CreateIndex(
                name: "ix_centros_costo_cost_center_code",
                schema: "admindb",
                table: "centros_costo",
                column: "cost_center_code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_centros_costo_department_id",
                schema: "admindb",
                table: "centros_costo",
                column: "department_id");

            migrationBuilder.CreateIndex(
                name: "ix_cuentas_account_code",
                schema: "admindb",
                table: "cuentas",
                column: "account_code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_cuentas_parent_account_id",
                schema: "admindb",
                table: "cuentas",
                column: "parent_account_id");

            migrationBuilder.CreateIndex(
                name: "ix_departamentos_department_code",
                schema: "admindb",
                table: "departamentos",
                column: "department_code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_notifications_recipient_is_read",
                schema: "admindb",
                table: "notifications",
                columns: new[] { "recipient", "is_read" });

            migrationBuilder.CreateIndex(
                name: "ix_presupuesto_detalle_master_budget_id_month",
                schema: "admindb",
                table: "presupuesto_detalle",
                columns: new[] { "master_budget_id", "month" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_presupuesto_maestro_account_id",
                schema: "admindb",
                table: "presupuesto_maestro",
                column: "account_id");

            migrationBuilder.CreateIndex(
                name: "ix_presupuesto_maestro_cost_center_id",
                schema: "admindb",
                table: "presupuesto_maestro",
                column: "cost_center_id");

            migrationBuilder.CreateIndex(
                name: "ix_presupuesto_maestro_department_id",
                schema: "admindb",
                table: "presupuesto_maestro",
                column: "department_id");

            migrationBuilder.CreateIndex(
                name: "ix_presupuesto_maestro_fiscal_year_account_id_department_id_co~",
                schema: "admindb",
                table: "presupuesto_maestro",
                columns: new[] { "fiscal_year", "account_id", "department_id", "cost_center_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "budget_status_history",
                schema: "admindb");

            migrationBuilder.DropTable(
                name: "notifications",
                schema: "admindb");

            migrationBuilder.DropTable(
                name: "presupuesto_detalle",
                schema: "admindb");

            migrationBuilder.DropTable(
                name: "presupuesto_maestro",
                schema: "admindb");

            migrationBuilder.DropTable(
                name: "centros_costo",
                schema: "admindb");

            migrationBuilder.DropTable(
                name: "cuentas",
                schema: "admindb");

            migrationBuilder.DropTable(
                name: "departamentos",
                schema: "admindb");
        }
    }
}
