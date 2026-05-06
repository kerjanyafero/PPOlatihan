using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PPO.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "employees",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    nip = table.Column<string>(type: "character varying(18)", maxLength: 18, nullable: false),
                    nama = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    email = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    unit_kerja = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    jabatan = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    golongan = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    tanggal_lahir = table.Column<DateOnly>(type: "date", nullable: false),
                    tanggal_mulai_bekerja = table.Column<DateOnly>(type: "date", nullable: false),
                    batas_usia_pensiun = table.Column<DateOnly>(type: "date", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    tanggal_pensiun_efektif = table.Column<DateOnly>(type: "date", nullable: true),
                    tanggal_akses_kadaluarsa = table.Column<DateOnly>(type: "date", nullable: true),
                    atasan_langsung_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_employees", x => x.id);
                    table.ForeignKey(
                        name: "fk_employees_employees_atasan_langsung_id",
                        column: x => x.atasan_langsung_id,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "app_users",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    username = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    password_hash = table.Column<string>(type: "text", nullable: false),
                    role = table.Column<string>(type: "text", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    employee_id = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_app_users", x => x.id);
                    table.ForeignKey(
                        name: "fk_app_users_employees_employee_id",
                        column: x => x.employee_id,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "dismissal_requests",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    employee_id = table.Column<Guid>(type: "uuid", nullable: false),
                    jenis_pemberhentian = table.Column<string>(type: "text", nullable: false),
                    hak_pensiun = table.Column<string>(type: "text", nullable: true),
                    status = table.Column<string>(type: "text", nullable: false),
                    alasan_permohonan = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    tanggal_efektif = table.Column<DateOnly>(type: "date", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_dismissal_requests", x => x.id);
                    table.ForeignKey(
                        name: "fk_dismissal_requests_employees_employee_id",
                        column: x => x.employee_id,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "mpp_requests",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    employee_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status = table.Column<string>(type: "text", nullable: false),
                    tanggal_mulai_mpp = table.Column<DateOnly>(type: "date", nullable: false),
                    tanggal_selesai_mpp = table.Column<DateOnly>(type: "date", nullable: false),
                    with_flexible_work = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_mpp_requests", x => x.id);
                    table.ForeignKey(
                        name: "fk_mpp_requests_employees_employee_id",
                        column: x => x.employee_id,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "pension_proposals",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    employee_id = table.Column<Guid>(type: "uuid", nullable: false),
                    dismissal_request_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status = table.Column<string>(type: "text", nullable: false),
                    tanggal_mulai_pensiun = table.Column<DateOnly>(type: "date", nullable: false),
                    nomor_pertek = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    tanggal_pertek = table.Column<DateOnly>(type: "date", nullable: true),
                    nomor_sk = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    tanggal_sk = table.Column<DateOnly>(type: "date", nullable: true),
                    taspen_claim_sent = table.Column<bool>(type: "boolean", nullable: false),
                    taspen_claim_sent_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_pension_proposals", x => x.id);
                    table.ForeignKey(
                        name: "fk_pension_proposals_dismissal_requests_dismissal_request_id",
                        column: x => x.dismissal_request_id,
                        principalTable: "dismissal_requests",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_pension_proposals_employees_employee_id",
                        column: x => x.employee_id,
                        principalTable: "employees",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "request_documents",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    dismissal_request_id = table.Column<Guid>(type: "uuid", nullable: true),
                    pension_proposal_id = table.Column<Guid>(type: "uuid", nullable: true),
                    mpp_request_id = table.Column<Guid>(type: "uuid", nullable: true),
                    nama_document = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    file_path = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    is_uploaded = table.Column<bool>(type: "boolean", nullable: false),
                    uploaded_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_request_documents", x => x.id);
                    table.ForeignKey(
                        name: "fk_request_documents_dismissal_requests_dismissal_request_id",
                        column: x => x.dismissal_request_id,
                        principalTable: "dismissal_requests",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_request_documents_mpp_requests_mpp_request_id",
                        column: x => x.mpp_request_id,
                        principalTable: "mpp_requests",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_request_documents_pension_proposals_pension_proposal_id",
                        column: x => x.pension_proposal_id,
                        principalTable: "pension_proposals",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "workflow_steps",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    dismissal_request_id = table.Column<Guid>(type: "uuid", nullable: true),
                    pension_proposal_id = table.Column<Guid>(type: "uuid", nullable: true),
                    mpp_request_id = table.Column<Guid>(type: "uuid", nullable: true),
                    actor_role = table.Column<string>(type: "text", nullable: false),
                    actor_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    action = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    catatan = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_workflow_steps", x => x.id);
                    table.ForeignKey(
                        name: "fk_workflow_steps_dismissal_requests_dismissal_request_id",
                        column: x => x.dismissal_request_id,
                        principalTable: "dismissal_requests",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_workflow_steps_mpp_requests_mpp_request_id",
                        column: x => x.mpp_request_id,
                        principalTable: "mpp_requests",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_workflow_steps_pension_proposals_pension_proposal_id",
                        column: x => x.pension_proposal_id,
                        principalTable: "pension_proposals",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_app_users_employee_id",
                table: "app_users",
                column: "employee_id");

            migrationBuilder.CreateIndex(
                name: "ix_app_users_username",
                table: "app_users",
                column: "username",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_dismissal_requests_employee_id",
                table: "dismissal_requests",
                column: "employee_id");

            migrationBuilder.CreateIndex(
                name: "ix_employees_atasan_langsung_id",
                table: "employees",
                column: "atasan_langsung_id");

            migrationBuilder.CreateIndex(
                name: "ix_employees_email",
                table: "employees",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_employees_nip",
                table: "employees",
                column: "nip",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_mpp_requests_employee_id",
                table: "mpp_requests",
                column: "employee_id");

            migrationBuilder.CreateIndex(
                name: "ix_pension_proposals_dismissal_request_id",
                table: "pension_proposals",
                column: "dismissal_request_id");

            migrationBuilder.CreateIndex(
                name: "ix_pension_proposals_employee_id",
                table: "pension_proposals",
                column: "employee_id");

            migrationBuilder.CreateIndex(
                name: "ix_request_documents_dismissal_request_id",
                table: "request_documents",
                column: "dismissal_request_id");

            migrationBuilder.CreateIndex(
                name: "ix_request_documents_mpp_request_id",
                table: "request_documents",
                column: "mpp_request_id");

            migrationBuilder.CreateIndex(
                name: "ix_request_documents_pension_proposal_id",
                table: "request_documents",
                column: "pension_proposal_id");

            migrationBuilder.CreateIndex(
                name: "ix_workflow_steps_dismissal_request_id",
                table: "workflow_steps",
                column: "dismissal_request_id");

            migrationBuilder.CreateIndex(
                name: "ix_workflow_steps_mpp_request_id",
                table: "workflow_steps",
                column: "mpp_request_id");

            migrationBuilder.CreateIndex(
                name: "ix_workflow_steps_pension_proposal_id",
                table: "workflow_steps",
                column: "pension_proposal_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "app_users");

            migrationBuilder.DropTable(
                name: "request_documents");

            migrationBuilder.DropTable(
                name: "workflow_steps");

            migrationBuilder.DropTable(
                name: "mpp_requests");

            migrationBuilder.DropTable(
                name: "pension_proposals");

            migrationBuilder.DropTable(
                name: "dismissal_requests");

            migrationBuilder.DropTable(
                name: "employees");
        }
    }
}
