using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IcfHub.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class BusinessDomain : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "hub_catalog");

            migrationBuilder.EnsureSchema(
                name: "hub_client");

            migrationBuilder.EnsureSchema(
                name: "hub_management");

            migrationBuilder.CreateTable(
                name: "achievements",
                schema: "hub_catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Code = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Criteria = table.Column<string>(type: "jsonb", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_achievements", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "alert_rules",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Status = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Condition = table.Column<string>(type: "jsonb", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_alert_rules", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_alert_rules_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "client_employees",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    UnitId = table.Column<Guid>(type: "uuid", nullable: true),
                    UserId = table.Column<Guid>(type: "uuid", nullable: true),
                    DisplayName = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    JobTitle = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: true),
                    Status = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_client_employees", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_client_employees_business_units_TenantId_UnitId",
                        columns: x => new { x.TenantId, x.UnitId },
                        principalTable: "business_units",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_client_employees_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "client_files",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    UnitId = table.Column<Guid>(type: "uuid", nullable: true),
                    StorageKey = table.Column<string>(type: "character varying(600)", maxLength: 600, nullable: false),
                    FileName = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    ContentType = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    SizeBytes = table.Column<long>(type: "bigint", nullable: false),
                    UploadedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_client_files", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_client_files_business_units_TenantId_UnitId",
                        columns: x => new { x.TenantId, x.UnitId },
                        principalTable: "business_units",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_client_files_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "client_products",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    UnitId = table.Column<Guid>(type: "uuid", nullable: true),
                    Name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_client_products", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_client_products_business_units_TenantId_UnitId",
                        columns: x => new { x.TenantId, x.UnitId },
                        principalTable: "business_units",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_client_products_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "data_processing_records",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    Purpose = table.Column<string>(type: "text", nullable: false),
                    LegalBasis = table.Column<string>(type: "text", nullable: true),
                    DataClassification = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    ApprovalStatus = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    ApprovedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    ApprovedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_data_processing_records", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_data_processing_records_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "dimensions",
                schema: "hub_catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Code = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dimensions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "feature_flags",
                schema: "hub_catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Key = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Enabled = table.Column<bool>(type: "boolean", nullable: false),
                    Rules = table.Column<string>(type: "jsonb", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_feature_flags", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "integration_connections",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    Provider = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Status = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    ConnectedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    LastSyncAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_integration_connections", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_integration_connections_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "methodology_versions",
                schema: "hub_catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Code = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Status = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    PublishedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    PublishedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_methodology_versions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "notifications",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    RecipientUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Body = table.Column<string>(type: "text", nullable: false),
                    ReadAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_notifications", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_notifications_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "onboarding_progress",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    UnitId = table.Column<Guid>(type: "uuid", nullable: true),
                    StepKey = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Status = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    CompletedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    CompletedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_onboarding_progress", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_onboarding_progress_business_units_TenantId_UnitId",
                        columns: x => new { x.TenantId, x.UnitId },
                        principalTable: "business_units",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_onboarding_progress_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "organizations",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Slug = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    Name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_organizations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "privacy_requests",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    RequesterUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Kind = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Status = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Details = table.Column<string>(type: "text", nullable: false),
                    ReviewedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    ResolvedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_privacy_requests", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_privacy_requests_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "retention_policies",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Rules = table.Column<string>(type: "jsonb", nullable: true),
                    EffectiveAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_retention_policies", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_retention_policies_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "security_incidents",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    ReportedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    Status = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    ResolvedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_security_incidents", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_security_incidents_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "segments",
                schema: "hub_catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_segments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "staff_capabilities",
                schema: "hub_catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Code = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_staff_capabilities", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "subscription_plans",
                schema: "hub_catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Code = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_subscription_plans", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "system_settings",
                schema: "hub_catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Key = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Value = table.Column<string>(type: "jsonb", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_system_settings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "user_streaks",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Kind = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    CurrentCount = table.Column<int>(type: "integer", nullable: false),
                    LastActivityOn = table.Column<DateOnly>(type: "date", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_streaks", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_user_streaks_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "xp_levels",
                schema: "hub_catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Position = table.Column<int>(type: "integer", nullable: false),
                    MinimumXp = table.Column<long>(type: "bigint", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_xp_levels", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "xp_rule_versions",
                schema: "hub_catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Code = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Points = table.Column<int>(type: "integer", nullable: true),
                    Criteria = table.Column<string>(type: "jsonb", nullable: true),
                    PublishedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_xp_rule_versions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "user_achievements",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    AchievementId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    AwardedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_achievements", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_user_achievements_achievements_AchievementId",
                        column: x => x.AchievementId,
                        principalSchema: "hub_catalog",
                        principalTable: "achievements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_user_achievements_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "data_import_batches",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    UnitId = table.Column<Guid>(type: "uuid", nullable: true),
                    ClientFileId = table.Column<Guid>(type: "uuid", nullable: true),
                    RequestedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Status = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Mapping = table.Column<string>(type: "jsonb", nullable: true),
                    ConfirmedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_data_import_batches", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_data_import_batches_business_units_TenantId_UnitId",
                        columns: x => new { x.TenantId, x.UnitId },
                        principalTable: "business_units",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_data_import_batches_client_files_TenantId_ClientFileId",
                        columns: x => new { x.TenantId, x.ClientFileId },
                        principalSchema: "hub_client",
                        principalTable: "client_files",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_data_import_batches_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "metric_definitions",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    DimensionId = table.Column<Guid>(type: "uuid", nullable: true),
                    Code = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Unit = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    FormulaReference = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_metric_definitions", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_metric_definitions_dimensions_DimensionId",
                        column: x => x.DimensionId,
                        principalSchema: "hub_catalog",
                        principalTable: "dimensions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_metric_definitions_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "integration_accounts",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    IntegrationConnectionId = table.Column<Guid>(type: "uuid", nullable: false),
                    UnitId = table.Column<Guid>(type: "uuid", nullable: true),
                    ExternalAccountId = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    DisplayName = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_integration_accounts", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_integration_accounts_business_units_TenantId_UnitId",
                        columns: x => new { x.TenantId, x.UnitId },
                        principalTable: "business_units",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_integration_accounts_integration_connections_TenantId_Integ~",
                        columns: x => new { x.TenantId, x.IntegrationConnectionId },
                        principalSchema: "hub_client",
                        principalTable: "integration_connections",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_integration_accounts_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "integration_credential_references",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    IntegrationConnectionId = table.Column<Guid>(type: "uuid", nullable: false),
                    SecretReference = table.Column<string>(type: "character varying(600)", maxLength: 600, nullable: false),
                    RotatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_integration_credential_references", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_integration_credential_references_integration_connections_T~",
                        columns: x => new { x.TenantId, x.IntegrationConnectionId },
                        principalSchema: "hub_client",
                        principalTable: "integration_connections",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_integration_credential_references_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "sync_jobs",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    IntegrationConnectionId = table.Column<Guid>(type: "uuid", nullable: false),
                    IdempotencyKey = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Status = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Attempts = table.Column<int>(type: "integer", nullable: false),
                    StartedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    FinishedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Failure = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sync_jobs", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_sync_jobs_integration_connections_TenantId_IntegrationConne~",
                        columns: x => new { x.TenantId, x.IntegrationConnectionId },
                        principalSchema: "hub_client",
                        principalTable: "integration_connections",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_sync_jobs_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "methodology_criteria",
                schema: "hub_catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    MethodologyVersionId = table.Column<Guid>(type: "uuid", nullable: false),
                    DimensionId = table.Column<Guid>(type: "uuid", nullable: true),
                    Code = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Definition = table.Column<string>(type: "jsonb", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_methodology_criteria", x => x.Id);
                    table.ForeignKey(
                        name: "FK_methodology_criteria_dimensions_DimensionId",
                        column: x => x.DimensionId,
                        principalSchema: "hub_catalog",
                        principalTable: "dimensions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_methodology_criteria_methodology_versions_MethodologyVersio~",
                        column: x => x.MethodologyVersionId,
                        principalSchema: "hub_catalog",
                        principalTable: "methodology_versions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "methodology_dimensions",
                schema: "hub_catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    MethodologyVersionId = table.Column<Guid>(type: "uuid", nullable: false),
                    DimensionId = table.Column<Guid>(type: "uuid", nullable: false),
                    Position = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_methodology_dimensions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_methodology_dimensions_dimensions_DimensionId",
                        column: x => x.DimensionId,
                        principalSchema: "hub_catalog",
                        principalTable: "dimensions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_methodology_dimensions_methodology_versions_MethodologyVers~",
                        column: x => x.MethodologyVersionId,
                        principalSchema: "hub_catalog",
                        principalTable: "methodology_versions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "notification_deliveries",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    NotificationId = table.Column<Guid>(type: "uuid", nullable: false),
                    Channel = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Status = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Attempts = table.Column<int>(type: "integer", nullable: false),
                    DeliveredAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Failure = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_notification_deliveries", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_notification_deliveries_notifications_TenantId_Notification~",
                        columns: x => new { x.TenantId, x.NotificationId },
                        principalSchema: "hub_client",
                        principalTable: "notifications",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_notification_deliveries_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "automation_rules",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    Trigger = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Conditions = table.Column<string>(type: "jsonb", nullable: true),
                    Actions = table.Column<string>(type: "jsonb", nullable: true),
                    Status = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    ApprovedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    ApprovedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_automation_rules", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_automation_rules_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "client_accounts",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: true),
                    Name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Status = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_client_accounts", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_client_accounts_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_client_accounts_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "consultants",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    DisplayName = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Status = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_consultants", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_consultants_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "internal_audit_events",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    ActorUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Action = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    ResourceType = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    ResourceId = table.Column<Guid>(type: "uuid", nullable: true),
                    TraceId = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: true),
                    Changes = table.Column<string>(type: "jsonb", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_internal_audit_events", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_internal_audit_events_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "internal_files",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    StorageKey = table.Column<string>(type: "character varying(600)", maxLength: 600, nullable: false),
                    FileName = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    ContentType = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    SizeBytes = table.Column<long>(type: "bigint", nullable: false),
                    UploadedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_internal_files", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_internal_files_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "migration_batches",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    Source = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    EntityType = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Status = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Mapping = table.Column<string>(type: "jsonb", nullable: true),
                    ApprovedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    AppliedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    RevertedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_migration_batches", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_migration_batches_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "pipelines",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pipelines", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_pipelines_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "prospect_companies",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Sector = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: true),
                    Source = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: true),
                    OwnerUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_prospect_companies", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_prospect_companies_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "service_offerings",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    Status = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_service_offerings", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_service_offerings_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "staff_roles",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    Code = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    Name = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_staff_roles", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_staff_roles_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "teams",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_teams", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_teams_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "work_templates",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Kind = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_work_templates", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_work_templates_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "retention_runs",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    RetentionPolicyId = table.Column<Guid>(type: "uuid", nullable: false),
                    Status = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Preview = table.Column<string>(type: "jsonb", nullable: true),
                    ApprovedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    ExecutedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_retention_runs", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_retention_runs_retention_policies_TenantId_RetentionPolicyId",
                        columns: x => new { x.TenantId, x.RetentionPolicyId },
                        principalSchema: "hub_client",
                        principalTable: "retention_policies",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_retention_runs_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "client_profiles",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    SegmentId = table.Column<Guid>(type: "uuid", nullable: true),
                    Objective = table.Column<string>(type: "text", nullable: true),
                    OperationalContext = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_client_profiles", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_client_profiles_segments_SegmentId",
                        column: x => x.SegmentId,
                        principalSchema: "hub_catalog",
                        principalTable: "segments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_client_profiles_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "diagnostic_templates",
                schema: "hub_catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    MethodologyVersionId = table.Column<Guid>(type: "uuid", nullable: false),
                    SegmentId = table.Column<Guid>(type: "uuid", nullable: true),
                    Name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_diagnostic_templates", x => x.Id);
                    table.ForeignKey(
                        name: "FK_diagnostic_templates_methodology_versions_MethodologyVersio~",
                        column: x => x.MethodologyVersionId,
                        principalSchema: "hub_catalog",
                        principalTable: "methodology_versions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_diagnostic_templates_segments_SegmentId",
                        column: x => x.SegmentId,
                        principalSchema: "hub_catalog",
                        principalTable: "segments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "subscription_plan_versions",
                schema: "hub_catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SubscriptionPlanId = table.Column<Guid>(type: "uuid", nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    Capabilities = table.Column<string>(type: "jsonb", nullable: true),
                    PublishedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_subscription_plan_versions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_subscription_plan_versions_subscription_plans_SubscriptionP~",
                        column: x => x.SubscriptionPlanId,
                        principalSchema: "hub_catalog",
                        principalTable: "subscription_plans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "data_import_rows",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    DataImportBatchId = table.Column<Guid>(type: "uuid", nullable: false),
                    RowNumber = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    NormalizedData = table.Column<string>(type: "jsonb", nullable: true),
                    Errors = table.Column<string>(type: "jsonb", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_data_import_rows", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_data_import_rows_data_import_batches_TenantId_DataImportBat~",
                        columns: x => new { x.TenantId, x.DataImportBatchId },
                        principalSchema: "hub_client",
                        principalTable: "data_import_batches",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_data_import_rows_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "source_events",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    IntegrationConnectionId = table.Column<Guid>(type: "uuid", nullable: false),
                    SyncJobId = table.Column<Guid>(type: "uuid", nullable: true),
                    ExternalEventId = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Kind = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Payload = table.Column<string>(type: "jsonb", nullable: true),
                    OccurredAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_source_events", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_source_events_integration_connections_TenantId_IntegrationC~",
                        columns: x => new { x.TenantId, x.IntegrationConnectionId },
                        principalSchema: "hub_client",
                        principalTable: "integration_connections",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_source_events_sync_jobs_TenantId_SyncJobId",
                        columns: x => new { x.TenantId, x.SyncJobId },
                        principalSchema: "hub_client",
                        principalTable: "sync_jobs",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_source_events_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "automation_executions",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    AutomationRuleId = table.Column<Guid>(type: "uuid", nullable: false),
                    IdempotencyKey = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Status = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Attempts = table.Column<int>(type: "integer", nullable: false),
                    StartedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    FinishedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Failure = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_automation_executions", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_automation_executions_automation_rules_OrganizationId_Autom~",
                        columns: x => new { x.OrganizationId, x.AutomationRuleId },
                        principalSchema: "hub_management",
                        principalTable: "automation_rules",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_automation_executions_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "portfolio_health_records",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    ClientAccountId = table.Column<Guid>(type: "uuid", nullable: false),
                    RecordedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Assessment = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Rationale = table.Column<string>(type: "text", nullable: false),
                    AssessedOn = table.Column<DateOnly>(type: "date", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_portfolio_health_records", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_portfolio_health_records_client_accounts_OrganizationId_Cli~",
                        columns: x => new { x.OrganizationId, x.ClientAccountId },
                        principalSchema: "hub_management",
                        principalTable: "client_accounts",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_portfolio_health_records_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "capacity_declarations",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    ConsultantId = table.Column<Guid>(type: "uuid", nullable: false),
                    ClientLimit = table.Column<int>(type: "integer", nullable: false),
                    EffectiveFrom = table.Column<DateOnly>(type: "date", nullable: false),
                    DeclaredByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Note = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_capacity_declarations", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_capacity_declarations_consultants_OrganizationId_Consultant~",
                        columns: x => new { x.OrganizationId, x.ConsultantId },
                        principalSchema: "hub_management",
                        principalTable: "consultants",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_capacity_declarations_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "consultant_meetings",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    ClientAccountId = table.Column<Guid>(type: "uuid", nullable: false),
                    ConsultantId = table.Column<Guid>(type: "uuid", nullable: true),
                    Title = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    StartsAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    EndsAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Status = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_consultant_meetings", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_consultant_meetings_client_accounts_OrganizationId_ClientAc~",
                        columns: x => new { x.OrganizationId, x.ClientAccountId },
                        principalSchema: "hub_management",
                        principalTable: "client_accounts",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_consultant_meetings_consultants_OrganizationId_ConsultantId",
                        columns: x => new { x.OrganizationId, x.ConsultantId },
                        principalSchema: "hub_management",
                        principalTable: "consultants",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_consultant_meetings_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "contracts",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    ClientAccountId = table.Column<Guid>(type: "uuid", nullable: false),
                    Number = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Status = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    StartsOn = table.Column<DateOnly>(type: "date", nullable: true),
                    EndsOn = table.Column<DateOnly>(type: "date", nullable: true),
                    DocumentId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_contracts", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_contracts_client_accounts_OrganizationId_ClientAccountId",
                        columns: x => new { x.OrganizationId, x.ClientAccountId },
                        principalSchema: "hub_management",
                        principalTable: "client_accounts",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_contracts_internal_files_OrganizationId_DocumentId",
                        columns: x => new { x.OrganizationId, x.DocumentId },
                        principalSchema: "hub_management",
                        principalTable: "internal_files",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_contracts_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "external_references",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    MigrationBatchId = table.Column<Guid>(type: "uuid", nullable: true),
                    Source = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    EntityType = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    ExternalId = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    LocalId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_external_references", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_external_references_migration_batches_OrganizationId_Migrat~",
                        columns: x => new { x.OrganizationId, x.MigrationBatchId },
                        principalSchema: "hub_management",
                        principalTable: "migration_batches",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_external_references_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "migration_rows",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    MigrationBatchId = table.Column<Guid>(type: "uuid", nullable: false),
                    RowNumber = table.Column<int>(type: "integer", nullable: false),
                    ExternalId = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: true),
                    Status = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Errors = table.Column<string>(type: "jsonb", nullable: true),
                    LocalId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_migration_rows", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_migration_rows_migration_batches_OrganizationId_MigrationBa~",
                        columns: x => new { x.OrganizationId, x.MigrationBatchId },
                        principalSchema: "hub_management",
                        principalTable: "migration_batches",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_migration_rows_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "pipeline_stages",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    PipelineId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Position = table.Column<int>(type: "integer", nullable: false),
                    ClosingState = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_pipeline_stages", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_pipeline_stages_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_pipeline_stages_pipelines_OrganizationId_PipelineId",
                        columns: x => new { x.OrganizationId, x.PipelineId },
                        principalSchema: "hub_management",
                        principalTable: "pipelines",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "contacts",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProspectCompanyId = table.Column<Guid>(type: "uuid", nullable: true),
                    ClientAccountId = table.Column<Guid>(type: "uuid", nullable: true),
                    Name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Email = table.Column<string>(type: "character varying(320)", maxLength: 320, nullable: true),
                    Phone = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_contacts", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_contacts_client_accounts_OrganizationId_ClientAccountId",
                        columns: x => new { x.OrganizationId, x.ClientAccountId },
                        principalSchema: "hub_management",
                        principalTable: "client_accounts",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_contacts_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_contacts_prospect_companies_OrganizationId_ProspectCompanyId",
                        columns: x => new { x.OrganizationId, x.ProspectCompanyId },
                        principalSchema: "hub_management",
                        principalTable: "prospect_companies",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "staff_memberships",
                schema: "hub_management",
                columns: table => new
                {
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    RoleId = table.Column<Guid>(type: "uuid", nullable: false),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_staff_memberships", x => new { x.OrganizationId, x.UserId });
                    table.ForeignKey(
                        name: "FK_staff_memberships_staff_roles_OrganizationId_RoleId",
                        columns: x => new { x.OrganizationId, x.RoleId },
                        principalSchema: "hub_management",
                        principalTable: "staff_roles",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "staff_role_capabilities",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    StaffRoleId = table.Column<Guid>(type: "uuid", nullable: false),
                    StaffCapabilityId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_staff_role_capabilities", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_staff_role_capabilities_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_staff_role_capabilities_staff_capabilities_StaffCapabilityId",
                        column: x => x.StaffCapabilityId,
                        principalSchema: "hub_catalog",
                        principalTable: "staff_capabilities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_staff_role_capabilities_staff_roles_OrganizationId_StaffRol~",
                        columns: x => new { x.OrganizationId, x.StaffRoleId },
                        principalSchema: "hub_management",
                        principalTable: "staff_roles",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "consultant_assignments",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    ClientAccountId = table.Column<Guid>(type: "uuid", nullable: false),
                    ConsultantId = table.Column<Guid>(type: "uuid", nullable: false),
                    TeamId = table.Column<Guid>(type: "uuid", nullable: true),
                    AssignedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    StartsAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    EndsAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Reason = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_consultant_assignments", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_consultant_assignments_client_accounts_OrganizationId_Clien~",
                        columns: x => new { x.OrganizationId, x.ClientAccountId },
                        principalSchema: "hub_management",
                        principalTable: "client_accounts",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_consultant_assignments_consultants_OrganizationId_Consultan~",
                        columns: x => new { x.OrganizationId, x.ConsultantId },
                        principalSchema: "hub_management",
                        principalTable: "consultants",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_consultant_assignments_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_consultant_assignments_teams_OrganizationId_TeamId",
                        columns: x => new { x.OrganizationId, x.TeamId },
                        principalSchema: "hub_management",
                        principalTable: "teams",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "team_members",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    TeamId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_team_members", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_team_members_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_team_members_teams_OrganizationId_TeamId",
                        columns: x => new { x.OrganizationId, x.TeamId },
                        principalSchema: "hub_management",
                        principalTable: "teams",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "work_template_versions",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    WorkTemplateId = table.Column<Guid>(type: "uuid", nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    Definition = table.Column<string>(type: "jsonb", nullable: true),
                    CreatedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_work_template_versions", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_work_template_versions_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_work_template_versions_work_templates_OrganizationId_WorkTe~",
                        columns: x => new { x.OrganizationId, x.WorkTemplateId },
                        principalSchema: "hub_management",
                        principalTable: "work_templates",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "diagnostic_questions",
                schema: "hub_catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DiagnosticTemplateId = table.Column<Guid>(type: "uuid", nullable: false),
                    DimensionId = table.Column<Guid>(type: "uuid", nullable: false),
                    Prompt = table.Column<string>(type: "text", nullable: false),
                    Position = table.Column<int>(type: "integer", nullable: false),
                    EvidenceRequired = table.Column<bool>(type: "boolean", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_diagnostic_questions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_diagnostic_questions_diagnostic_templates_DiagnosticTemplat~",
                        column: x => x.DiagnosticTemplateId,
                        principalSchema: "hub_catalog",
                        principalTable: "diagnostic_templates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_diagnostic_questions_dimensions_DimensionId",
                        column: x => x.DimensionId,
                        principalSchema: "hub_catalog",
                        principalTable: "dimensions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "diagnostics",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    UnitId = table.Column<Guid>(type: "uuid", nullable: true),
                    DiagnosticTemplateId = table.Column<Guid>(type: "uuid", nullable: false),
                    Status = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    PeriodStart = table.Column<DateOnly>(type: "date", nullable: false),
                    PeriodEnd = table.Column<DateOnly>(type: "date", nullable: false),
                    StartedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_diagnostics", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_diagnostics_business_units_TenantId_UnitId",
                        columns: x => new { x.TenantId, x.UnitId },
                        principalTable: "business_units",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_diagnostics_diagnostic_templates_DiagnosticTemplateId",
                        column: x => x.DiagnosticTemplateId,
                        principalSchema: "hub_catalog",
                        principalTable: "diagnostic_templates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_diagnostics_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tenant_subscriptions",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    SubscriptionPlanVersionId = table.Column<Guid>(type: "uuid", nullable: false),
                    Status = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    StartsAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    EndsAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tenant_subscriptions", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_tenant_subscriptions_subscription_plan_versions_Subscriptio~",
                        column: x => x.SubscriptionPlanVersionId,
                        principalSchema: "hub_catalog",
                        principalTable: "subscription_plan_versions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tenant_subscriptions_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "source_entities",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    IntegrationAccountId = table.Column<Guid>(type: "uuid", nullable: false),
                    SourceEventId = table.Column<Guid>(type: "uuid", nullable: true),
                    EntityType = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    ExternalId = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    NormalizedData = table.Column<string>(type: "jsonb", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_source_entities", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_source_entities_integration_accounts_TenantId_IntegrationAc~",
                        columns: x => new { x.TenantId, x.IntegrationAccountId },
                        principalSchema: "hub_client",
                        principalTable: "integration_accounts",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_source_entities_source_events_TenantId_SourceEventId",
                        columns: x => new { x.TenantId, x.SourceEventId },
                        principalSchema: "hub_client",
                        principalTable: "source_events",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_source_entities_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "meeting_notes",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    MeetingId = table.Column<Guid>(type: "uuid", nullable: false),
                    AuthorUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Text = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_meeting_notes", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_meeting_notes_consultant_meetings_OrganizationId_MeetingId",
                        columns: x => new { x.OrganizationId, x.MeetingId },
                        principalSchema: "hub_management",
                        principalTable: "consultant_meetings",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_meeting_notes_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "client_onboardings",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    ClientAccountId = table.Column<Guid>(type: "uuid", nullable: false),
                    ContractId = table.Column<Guid>(type: "uuid", nullable: true),
                    ResponsibleUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    Status = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    CompletedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_client_onboardings", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_client_onboardings_client_accounts_OrganizationId_ClientAcc~",
                        columns: x => new { x.OrganizationId, x.ClientAccountId },
                        principalSchema: "hub_management",
                        principalTable: "client_accounts",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_client_onboardings_contracts_OrganizationId_ContractId",
                        columns: x => new { x.OrganizationId, x.ContractId },
                        principalSchema: "hub_management",
                        principalTable: "contracts",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_client_onboardings_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "contract_services",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    ContractId = table.Column<Guid>(type: "uuid", nullable: false),
                    ServiceOfferingId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_contract_services", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_contract_services_contracts_OrganizationId_ContractId",
                        columns: x => new { x.OrganizationId, x.ContractId },
                        principalSchema: "hub_management",
                        principalTable: "contracts",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_contract_services_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_contract_services_service_offerings_OrganizationId_ServiceO~",
                        columns: x => new { x.OrganizationId, x.ServiceOfferingId },
                        principalSchema: "hub_management",
                        principalTable: "service_offerings",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "projects",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    ClientAccountId = table.Column<Guid>(type: "uuid", nullable: true),
                    ContractId = table.Column<Guid>(type: "uuid", nullable: true),
                    TeamId = table.Column<Guid>(type: "uuid", nullable: true),
                    Title = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    OwnerUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    Status = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    StartsOn = table.Column<DateOnly>(type: "date", nullable: true),
                    DueOn = table.Column<DateOnly>(type: "date", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_projects", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_projects_client_accounts_OrganizationId_ClientAccountId",
                        columns: x => new { x.OrganizationId, x.ClientAccountId },
                        principalSchema: "hub_management",
                        principalTable: "client_accounts",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_projects_contracts_OrganizationId_ContractId",
                        columns: x => new { x.OrganizationId, x.ContractId },
                        principalSchema: "hub_management",
                        principalTable: "contracts",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_projects_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_projects_teams_OrganizationId_TeamId",
                        columns: x => new { x.OrganizationId, x.TeamId },
                        principalSchema: "hub_management",
                        principalTable: "teams",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "leads",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProspectCompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    ContactId = table.Column<Guid>(type: "uuid", nullable: true),
                    Source = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    OwnerUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    Status = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_leads", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_leads_contacts_OrganizationId_ContactId",
                        columns: x => new { x.OrganizationId, x.ContactId },
                        principalSchema: "hub_management",
                        principalTable: "contacts",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_leads_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_leads_prospect_companies_OrganizationId_ProspectCompanyId",
                        columns: x => new { x.OrganizationId, x.ProspectCompanyId },
                        principalSchema: "hub_management",
                        principalTable: "prospect_companies",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "recurrences",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    WorkTemplateVersionId = table.Column<Guid>(type: "uuid", nullable: false),
                    Timezone = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Schedule = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    StartsAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    EndsAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Status = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_recurrences", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_recurrences_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_recurrences_work_template_versions_OrganizationId_WorkTempl~",
                        columns: x => new { x.OrganizationId, x.WorkTemplateVersionId },
                        principalSchema: "hub_management",
                        principalTable: "work_template_versions",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "diagnostic_options",
                schema: "hub_catalog",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    DiagnosticQuestionId = table.Column<Guid>(type: "uuid", nullable: false),
                    Text = table.Column<string>(type: "text", nullable: false),
                    Position = table.Column<int>(type: "integer", nullable: false),
                    CriterionValue = table.Column<decimal>(type: "numeric(24,8)", precision: 24, scale: 8, nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_diagnostic_options", x => x.Id);
                    table.ForeignKey(
                        name: "FK_diagnostic_options_diagnostic_questions_DiagnosticQuestionId",
                        column: x => x.DiagnosticQuestionId,
                        principalSchema: "hub_catalog",
                        principalTable: "diagnostic_questions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ai_runs",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    DiagnosticId = table.Column<Guid>(type: "uuid", nullable: true),
                    RequestedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Status = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    SourceReferences = table.Column<string>(type: "jsonb", nullable: true),
                    ModelReference = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: true),
                    CompletedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ai_runs", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_ai_runs_diagnostics_TenantId_DiagnosticId",
                        columns: x => new { x.TenantId, x.DiagnosticId },
                        principalSchema: "hub_client",
                        principalTable: "diagnostics",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ai_runs_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "completion_requests",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    DiagnosticId = table.Column<Guid>(type: "uuid", nullable: false),
                    DimensionId = table.Column<Guid>(type: "uuid", nullable: true),
                    RequestedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Details = table.Column<string>(type: "text", nullable: false),
                    Status = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_completion_requests", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_completion_requests_diagnostics_TenantId_DiagnosticId",
                        columns: x => new { x.TenantId, x.DiagnosticId },
                        principalSchema: "hub_client",
                        principalTable: "diagnostics",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_completion_requests_dimensions_DimensionId",
                        column: x => x.DimensionId,
                        principalSchema: "hub_catalog",
                        principalTable: "dimensions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_completion_requests_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "diagnostic_reviews",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    DiagnosticId = table.Column<Guid>(type: "uuid", nullable: false),
                    ReviewerUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Status = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_diagnostic_reviews", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_diagnostic_reviews_diagnostics_TenantId_DiagnosticId",
                        columns: x => new { x.TenantId, x.DiagnosticId },
                        principalSchema: "hub_client",
                        principalTable: "diagnostics",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_diagnostic_reviews_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "diagnostic_runs",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    DiagnosticId = table.Column<Guid>(type: "uuid", nullable: false),
                    IdempotencyKey = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Status = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    StartedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CompletedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Failure = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_diagnostic_runs", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_diagnostic_runs_diagnostics_TenantId_DiagnosticId",
                        columns: x => new { x.TenantId, x.DiagnosticId },
                        principalSchema: "hub_client",
                        principalTable: "diagnostics",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_diagnostic_runs_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "goals",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    UnitId = table.Column<Guid>(type: "uuid", nullable: true),
                    DiagnosticId = table.Column<Guid>(type: "uuid", nullable: true),
                    MetricDefinitionId = table.Column<Guid>(type: "uuid", nullable: true),
                    DimensionId = table.Column<Guid>(type: "uuid", nullable: true),
                    Title = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    TargetValue = table.Column<decimal>(type: "numeric(24,8)", precision: 24, scale: 8, nullable: true),
                    PeriodStart = table.Column<DateOnly>(type: "date", nullable: false),
                    DueOn = table.Column<DateOnly>(type: "date", nullable: true),
                    ResponsibleUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    Status = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_goals", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_goals_business_units_TenantId_UnitId",
                        columns: x => new { x.TenantId, x.UnitId },
                        principalTable: "business_units",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_goals_diagnostics_TenantId_DiagnosticId",
                        columns: x => new { x.TenantId, x.DiagnosticId },
                        principalSchema: "hub_client",
                        principalTable: "diagnostics",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_goals_dimensions_DimensionId",
                        column: x => x.DimensionId,
                        principalSchema: "hub_catalog",
                        principalTable: "dimensions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_goals_metric_definitions_TenantId_MetricDefinitionId",
                        columns: x => new { x.TenantId, x.MetricDefinitionId },
                        principalSchema: "hub_client",
                        principalTable: "metric_definitions",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_goals_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "subscription_requests",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantSubscriptionId = table.Column<Guid>(type: "uuid", nullable: true),
                    RequestedPlanVersionId = table.Column<Guid>(type: "uuid", nullable: true),
                    RequestedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Kind = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Status = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    ReviewedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    ReviewedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_subscription_requests", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_subscription_requests_subscription_plan_versions_RequestedP~",
                        column: x => x.RequestedPlanVersionId,
                        principalSchema: "hub_catalog",
                        principalTable: "subscription_plan_versions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_subscription_requests_tenant_subscriptions_TenantId_TenantS~",
                        columns: x => new { x.TenantId, x.TenantSubscriptionId },
                        principalSchema: "hub_client",
                        principalTable: "tenant_subscriptions",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_subscription_requests_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "metric_snapshots",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    MetricDefinitionId = table.Column<Guid>(type: "uuid", nullable: false),
                    UnitId = table.Column<Guid>(type: "uuid", nullable: true),
                    SourceEntityId = table.Column<Guid>(type: "uuid", nullable: true),
                    DataImportRowId = table.Column<Guid>(type: "uuid", nullable: true),
                    EnteredByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    Value = table.Column<decimal>(type: "numeric(24,8)", precision: 24, scale: 8, nullable: false),
                    PeriodStart = table.Column<DateOnly>(type: "date", nullable: false),
                    PeriodEnd = table.Column<DateOnly>(type: "date", nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_metric_snapshots", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_metric_snapshots_business_units_TenantId_UnitId",
                        columns: x => new { x.TenantId, x.UnitId },
                        principalTable: "business_units",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_metric_snapshots_data_import_rows_TenantId_DataImportRowId",
                        columns: x => new { x.TenantId, x.DataImportRowId },
                        principalSchema: "hub_client",
                        principalTable: "data_import_rows",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_metric_snapshots_metric_definitions_TenantId_MetricDefiniti~",
                        columns: x => new { x.TenantId, x.MetricDefinitionId },
                        principalSchema: "hub_client",
                        principalTable: "metric_definitions",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_metric_snapshots_source_entities_TenantId_SourceEntityId",
                        columns: x => new { x.TenantId, x.SourceEntityId },
                        principalSchema: "hub_client",
                        principalTable: "source_entities",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_metric_snapshots_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "client_onboarding_steps",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    OnboardingId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Position = table.Column<int>(type: "integer", nullable: false),
                    ResponsibleUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    DueAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CompletedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_client_onboarding_steps", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_client_onboarding_steps_client_onboardings_OrganizationId_O~",
                        columns: x => new { x.OrganizationId, x.OnboardingId },
                        principalSchema: "hub_management",
                        principalTable: "client_onboardings",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_client_onboarding_steps_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "milestones",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProjectId = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    DueOn = table.Column<DateOnly>(type: "date", nullable: true),
                    CompletedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_milestones", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_milestones_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_milestones_projects_OrganizationId_ProjectId",
                        columns: x => new { x.OrganizationId, x.ProjectId },
                        principalSchema: "hub_management",
                        principalTable: "projects",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "opportunities",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    LeadId = table.Column<Guid>(type: "uuid", nullable: true),
                    ProspectCompanyId = table.Column<Guid>(type: "uuid", nullable: false),
                    PipelineId = table.Column<Guid>(type: "uuid", nullable: false),
                    PipelineStageId = table.Column<Guid>(type: "uuid", nullable: false),
                    OwnerUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    Title = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Amount = table.Column<decimal>(type: "numeric(24,8)", precision: 24, scale: 8, nullable: true),
                    Currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    ExpectedCloseOn = table.Column<DateOnly>(type: "date", nullable: true),
                    ClosedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LossReason = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_opportunities", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_opportunities_leads_OrganizationId_LeadId",
                        columns: x => new { x.OrganizationId, x.LeadId },
                        principalSchema: "hub_management",
                        principalTable: "leads",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_opportunities_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_opportunities_pipeline_stages_OrganizationId_PipelineStageId",
                        columns: x => new { x.OrganizationId, x.PipelineStageId },
                        principalSchema: "hub_management",
                        principalTable: "pipeline_stages",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_opportunities_pipelines_OrganizationId_PipelineId",
                        columns: x => new { x.OrganizationId, x.PipelineId },
                        principalSchema: "hub_management",
                        principalTable: "pipelines",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_opportunities_prospect_companies_OrganizationId_ProspectCom~",
                        columns: x => new { x.OrganizationId, x.ProspectCompanyId },
                        principalSchema: "hub_management",
                        principalTable: "prospect_companies",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "diagnostic_answers",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    DiagnosticId = table.Column<Guid>(type: "uuid", nullable: false),
                    DiagnosticQuestionId = table.Column<Guid>(type: "uuid", nullable: false),
                    DiagnosticOptionId = table.Column<Guid>(type: "uuid", nullable: true),
                    Response = table.Column<string>(type: "text", nullable: true),
                    AnsweredByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_diagnostic_answers", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_diagnostic_answers_diagnostic_options_DiagnosticOptionId",
                        column: x => x.DiagnosticOptionId,
                        principalSchema: "hub_catalog",
                        principalTable: "diagnostic_options",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_diagnostic_answers_diagnostic_questions_DiagnosticQuestionId",
                        column: x => x.DiagnosticQuestionId,
                        principalSchema: "hub_catalog",
                        principalTable: "diagnostic_questions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_diagnostic_answers_diagnostics_TenantId_DiagnosticId",
                        columns: x => new { x.TenantId, x.DiagnosticId },
                        principalSchema: "hub_client",
                        principalTable: "diagnostics",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_diagnostic_answers_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ai_drafts",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    AiRunId = table.Column<Guid>(type: "uuid", nullable: false),
                    Kind = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Content = table.Column<string>(type: "jsonb", nullable: true),
                    ReviewedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    ReviewedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Decision = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ai_drafts", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_ai_drafts_ai_runs_TenantId_AiRunId",
                        columns: x => new { x.TenantId, x.AiRunId },
                        principalSchema: "hub_client",
                        principalTable: "ai_runs",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ai_drafts_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "dimension_scores",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    DiagnosticRunId = table.Column<Guid>(type: "uuid", nullable: false),
                    DimensionId = table.Column<Guid>(type: "uuid", nullable: false),
                    MaturityValue = table.Column<decimal>(type: "numeric(24,8)", precision: 24, scale: 8, nullable: true),
                    DataSufficiency = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Explanation = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dimension_scores", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_dimension_scores_diagnostic_runs_TenantId_DiagnosticRunId",
                        columns: x => new { x.TenantId, x.DiagnosticRunId },
                        principalSchema: "hub_client",
                        principalTable: "diagnostic_runs",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_dimension_scores_dimensions_DimensionId",
                        column: x => x.DimensionId,
                        principalSchema: "hub_catalog",
                        principalTable: "dimensions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_dimension_scores_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "recommendations",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    DiagnosticRunId = table.Column<Guid>(type: "uuid", nullable: false),
                    DimensionId = table.Column<Guid>(type: "uuid", nullable: true),
                    Title = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Explanation = table.Column<string>(type: "text", nullable: false),
                    Status = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_recommendations", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_recommendations_diagnostic_runs_TenantId_DiagnosticRunId",
                        columns: x => new { x.TenantId, x.DiagnosticRunId },
                        principalSchema: "hub_client",
                        principalTable: "diagnostic_runs",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_recommendations_dimensions_DimensionId",
                        column: x => x.DimensionId,
                        principalSchema: "hub_catalog",
                        principalTable: "dimensions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_recommendations_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "action_plans",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    UnitId = table.Column<Guid>(type: "uuid", nullable: true),
                    DiagnosticId = table.Column<Guid>(type: "uuid", nullable: true),
                    GoalId = table.Column<Guid>(type: "uuid", nullable: true),
                    Title = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Status = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    OwnerUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_action_plans", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_action_plans_business_units_TenantId_UnitId",
                        columns: x => new { x.TenantId, x.UnitId },
                        principalTable: "business_units",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_action_plans_diagnostics_TenantId_DiagnosticId",
                        columns: x => new { x.TenantId, x.DiagnosticId },
                        principalSchema: "hub_client",
                        principalTable: "diagnostics",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_action_plans_goals_TenantId_GoalId",
                        columns: x => new { x.TenantId, x.GoalId },
                        principalSchema: "hub_client",
                        principalTable: "goals",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_action_plans_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "goal_progress",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    GoalId = table.Column<Guid>(type: "uuid", nullable: false),
                    MetricSnapshotId = table.Column<Guid>(type: "uuid", nullable: true),
                    Value = table.Column<decimal>(type: "numeric(24,8)", precision: 24, scale: 8, nullable: false),
                    ObservedOn = table.Column<DateOnly>(type: "date", nullable: false),
                    RecordedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_goal_progress", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_goal_progress_goals_TenantId_GoalId",
                        columns: x => new { x.TenantId, x.GoalId },
                        principalSchema: "hub_client",
                        principalTable: "goals",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_goal_progress_metric_snapshots_TenantId_MetricSnapshotId",
                        columns: x => new { x.TenantId, x.MetricSnapshotId },
                        principalSchema: "hub_client",
                        principalTable: "metric_snapshots",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_goal_progress_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "work_tasks",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProjectId = table.Column<Guid>(type: "uuid", nullable: true),
                    ParentTaskId = table.Column<Guid>(type: "uuid", nullable: true),
                    MilestoneId = table.Column<Guid>(type: "uuid", nullable: true),
                    Title = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Priority = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: true),
                    AssigneeUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    DueAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CompletedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_work_tasks", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_work_tasks_milestones_OrganizationId_MilestoneId",
                        columns: x => new { x.OrganizationId, x.MilestoneId },
                        principalSchema: "hub_management",
                        principalTable: "milestones",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_work_tasks_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_work_tasks_projects_OrganizationId_ProjectId",
                        columns: x => new { x.OrganizationId, x.ProjectId },
                        principalSchema: "hub_management",
                        principalTable: "projects",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_work_tasks_work_tasks_OrganizationId_ParentTaskId",
                        columns: x => new { x.OrganizationId, x.ParentTaskId },
                        principalSchema: "hub_management",
                        principalTable: "work_tasks",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "commercial_activities",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    LeadId = table.Column<Guid>(type: "uuid", nullable: true),
                    OpportunityId = table.Column<Guid>(type: "uuid", nullable: true),
                    ResponsibleUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Kind = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Subject = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    DueAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CompletedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_commercial_activities", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_commercial_activities_leads_OrganizationId_LeadId",
                        columns: x => new { x.OrganizationId, x.LeadId },
                        principalSchema: "hub_management",
                        principalTable: "leads",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_commercial_activities_opportunities_OrganizationId_Opportun~",
                        columns: x => new { x.OrganizationId, x.OpportunityId },
                        principalSchema: "hub_management",
                        principalTable: "opportunities",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_commercial_activities_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "opportunity_contacts",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    OpportunityId = table.Column<Guid>(type: "uuid", nullable: false),
                    ContactId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_opportunity_contacts", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_opportunity_contacts_contacts_OrganizationId_ContactId",
                        columns: x => new { x.OrganizationId, x.ContactId },
                        principalSchema: "hub_management",
                        principalTable: "contacts",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_opportunity_contacts_opportunities_OrganizationId_Opportuni~",
                        columns: x => new { x.OrganizationId, x.OpportunityId },
                        principalSchema: "hub_management",
                        principalTable: "opportunities",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_opportunity_contacts_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "opportunity_conversions",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    OpportunityId = table.Column<Guid>(type: "uuid", nullable: false),
                    ClientAccountId = table.Column<Guid>(type: "uuid", nullable: false),
                    ContractId = table.Column<Guid>(type: "uuid", nullable: true),
                    OnboardingId = table.Column<Guid>(type: "uuid", nullable: true),
                    ActorUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    IdempotencyKey = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_opportunity_conversions", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_opportunity_conversions_client_accounts_OrganizationId_Clie~",
                        columns: x => new { x.OrganizationId, x.ClientAccountId },
                        principalSchema: "hub_management",
                        principalTable: "client_accounts",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_opportunity_conversions_client_onboardings_OrganizationId_O~",
                        columns: x => new { x.OrganizationId, x.OnboardingId },
                        principalSchema: "hub_management",
                        principalTable: "client_onboardings",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_opportunity_conversions_contracts_OrganizationId_ContractId",
                        columns: x => new { x.OrganizationId, x.ContractId },
                        principalSchema: "hub_management",
                        principalTable: "contracts",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_opportunity_conversions_opportunities_OrganizationId_Opport~",
                        columns: x => new { x.OrganizationId, x.OpportunityId },
                        principalSchema: "hub_management",
                        principalTable: "opportunities",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_opportunity_conversions_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "opportunity_stage_changes",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    OpportunityId = table.Column<Guid>(type: "uuid", nullable: false),
                    FromStageId = table.Column<Guid>(type: "uuid", nullable: true),
                    ToStageId = table.Column<Guid>(type: "uuid", nullable: false),
                    ActorUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Reason = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_opportunity_stage_changes", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_opportunity_stage_changes_opportunities_OrganizationId_Oppo~",
                        columns: x => new { x.OrganizationId, x.OpportunityId },
                        principalSchema: "hub_management",
                        principalTable: "opportunities",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_opportunity_stage_changes_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_opportunity_stage_changes_pipeline_stages_OrganizationId_Fr~",
                        columns: x => new { x.OrganizationId, x.FromStageId },
                        principalSchema: "hub_management",
                        principalTable: "pipeline_stages",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_opportunity_stage_changes_pipeline_stages_OrganizationId_To~",
                        columns: x => new { x.OrganizationId, x.ToStageId },
                        principalSchema: "hub_management",
                        principalTable: "pipeline_stages",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "proposals",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    OpportunityId = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Status = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_proposals", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_proposals_opportunities_OrganizationId_OpportunityId",
                        columns: x => new { x.OrganizationId, x.OpportunityId },
                        principalSchema: "hub_management",
                        principalTable: "opportunities",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_proposals_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "diagnostic_evidence",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    DiagnosticId = table.Column<Guid>(type: "uuid", nullable: false),
                    DiagnosticAnswerId = table.Column<Guid>(type: "uuid", nullable: true),
                    ClientFileId = table.Column<Guid>(type: "uuid", nullable: true),
                    Description = table.Column<string>(type: "text", nullable: false),
                    SubmittedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_diagnostic_evidence", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_diagnostic_evidence_client_files_TenantId_ClientFileId",
                        columns: x => new { x.TenantId, x.ClientFileId },
                        principalSchema: "hub_client",
                        principalTable: "client_files",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_diagnostic_evidence_diagnostic_answers_TenantId_DiagnosticA~",
                        columns: x => new { x.TenantId, x.DiagnosticAnswerId },
                        principalSchema: "hub_client",
                        principalTable: "diagnostic_answers",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_diagnostic_evidence_diagnostics_TenantId_DiagnosticId",
                        columns: x => new { x.TenantId, x.DiagnosticId },
                        principalSchema: "hub_client",
                        principalTable: "diagnostics",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_diagnostic_evidence_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "improvement_priorities",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    DiagnosticRunId = table.Column<Guid>(type: "uuid", nullable: true),
                    MetricSnapshotId = table.Column<Guid>(type: "uuid", nullable: true),
                    RecommendationId = table.Column<Guid>(type: "uuid", nullable: true),
                    DimensionId = table.Column<Guid>(type: "uuid", nullable: true),
                    UnitId = table.Column<Guid>(type: "uuid", nullable: true),
                    Title = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Explanation = table.Column<string>(type: "text", nullable: false),
                    Status = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_improvement_priorities", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_improvement_priorities_business_units_TenantId_UnitId",
                        columns: x => new { x.TenantId, x.UnitId },
                        principalTable: "business_units",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_improvement_priorities_diagnostic_runs_TenantId_DiagnosticR~",
                        columns: x => new { x.TenantId, x.DiagnosticRunId },
                        principalSchema: "hub_client",
                        principalTable: "diagnostic_runs",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_improvement_priorities_dimensions_DimensionId",
                        column: x => x.DimensionId,
                        principalSchema: "hub_catalog",
                        principalTable: "dimensions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_improvement_priorities_metric_snapshots_TenantId_MetricSnap~",
                        columns: x => new { x.TenantId, x.MetricSnapshotId },
                        principalSchema: "hub_client",
                        principalTable: "metric_snapshots",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_improvement_priorities_recommendations_TenantId_Recommendat~",
                        columns: x => new { x.TenantId, x.RecommendationId },
                        principalSchema: "hub_client",
                        principalTable: "recommendations",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_improvement_priorities_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "action_items",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    ActionPlanId = table.Column<Guid>(type: "uuid", nullable: false),
                    DimensionId = table.Column<Guid>(type: "uuid", nullable: true),
                    Title = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    Priority = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: true),
                    Status = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    AssigneeUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    DueAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CompletedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_action_items", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_action_items_action_plans_TenantId_ActionPlanId",
                        columns: x => new { x.TenantId, x.ActionPlanId },
                        principalSchema: "hub_client",
                        principalTable: "action_plans",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_action_items_dimensions_DimensionId",
                        column: x => x.DimensionId,
                        principalSchema: "hub_catalog",
                        principalTable: "dimensions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_action_items_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "intelligence_links",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    WorkTaskId = table.Column<Guid>(type: "uuid", nullable: true),
                    ProjectId = table.Column<Guid>(type: "uuid", nullable: true),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    UnitId = table.Column<Guid>(type: "uuid", nullable: true),
                    DiagnosticId = table.Column<Guid>(type: "uuid", nullable: true),
                    DimensionId = table.Column<Guid>(type: "uuid", nullable: true),
                    GoalId = table.Column<Guid>(type: "uuid", nullable: true),
                    ActionPlanId = table.Column<Guid>(type: "uuid", nullable: true),
                    MetricDefinitionId = table.Column<Guid>(type: "uuid", nullable: true),
                    LinkedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_intelligence_links", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_intelligence_links_action_plans_TenantId_ActionPlanId",
                        columns: x => new { x.TenantId, x.ActionPlanId },
                        principalSchema: "hub_client",
                        principalTable: "action_plans",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_intelligence_links_business_units_TenantId_UnitId",
                        columns: x => new { x.TenantId, x.UnitId },
                        principalTable: "business_units",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_intelligence_links_diagnostics_TenantId_DiagnosticId",
                        columns: x => new { x.TenantId, x.DiagnosticId },
                        principalSchema: "hub_client",
                        principalTable: "diagnostics",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_intelligence_links_dimensions_DimensionId",
                        column: x => x.DimensionId,
                        principalSchema: "hub_catalog",
                        principalTable: "dimensions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_intelligence_links_goals_TenantId_GoalId",
                        columns: x => new { x.TenantId, x.GoalId },
                        principalSchema: "hub_client",
                        principalTable: "goals",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_intelligence_links_metric_definitions_TenantId_MetricDefini~",
                        columns: x => new { x.TenantId, x.MetricDefinitionId },
                        principalSchema: "hub_client",
                        principalTable: "metric_definitions",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_intelligence_links_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_intelligence_links_projects_OrganizationId_ProjectId",
                        columns: x => new { x.OrganizationId, x.ProjectId },
                        principalSchema: "hub_management",
                        principalTable: "projects",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_intelligence_links_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_intelligence_links_work_tasks_OrganizationId_WorkTaskId",
                        columns: x => new { x.OrganizationId, x.WorkTaskId },
                        principalSchema: "hub_management",
                        principalTable: "work_tasks",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "recurrence_occurrences",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    RecurrenceId = table.Column<Guid>(type: "uuid", nullable: false),
                    ScheduledAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    ProjectId = table.Column<Guid>(type: "uuid", nullable: true),
                    WorkTaskId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_recurrence_occurrences", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_recurrence_occurrences_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_recurrence_occurrences_projects_OrganizationId_ProjectId",
                        columns: x => new { x.OrganizationId, x.ProjectId },
                        principalSchema: "hub_management",
                        principalTable: "projects",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_recurrence_occurrences_recurrences_OrganizationId_Recurrenc~",
                        columns: x => new { x.OrganizationId, x.RecurrenceId },
                        principalSchema: "hub_management",
                        principalTable: "recurrences",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_recurrence_occurrences_work_tasks_OrganizationId_WorkTaskId",
                        columns: x => new { x.OrganizationId, x.WorkTaskId },
                        principalSchema: "hub_management",
                        principalTable: "work_tasks",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "work_checklist_items",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    WorkTaskId = table.Column<Guid>(type: "uuid", nullable: false),
                    Text = table.Column<string>(type: "text", nullable: false),
                    Position = table.Column<int>(type: "integer", nullable: false),
                    CompletedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CompletedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_work_checklist_items", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_work_checklist_items_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_work_checklist_items_work_tasks_OrganizationId_WorkTaskId",
                        columns: x => new { x.OrganizationId, x.WorkTaskId },
                        principalSchema: "hub_management",
                        principalTable: "work_tasks",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "work_shares",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    WorkTaskId = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    SharedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Content = table.Column<string>(type: "text", nullable: false),
                    RevokedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_work_shares", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_work_shares_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_work_shares_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_work_shares_work_tasks_OrganizationId_WorkTaskId",
                        columns: x => new { x.OrganizationId, x.WorkTaskId },
                        principalSchema: "hub_management",
                        principalTable: "work_tasks",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "work_task_attachments",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    WorkTaskId = table.Column<Guid>(type: "uuid", nullable: false),
                    InternalFileId = table.Column<Guid>(type: "uuid", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_work_task_attachments", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_work_task_attachments_internal_files_OrganizationId_Interna~",
                        columns: x => new { x.OrganizationId, x.InternalFileId },
                        principalSchema: "hub_management",
                        principalTable: "internal_files",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_work_task_attachments_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_work_task_attachments_work_tasks_OrganizationId_WorkTaskId",
                        columns: x => new { x.OrganizationId, x.WorkTaskId },
                        principalSchema: "hub_management",
                        principalTable: "work_tasks",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "work_task_changes",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    WorkTaskId = table.Column<Guid>(type: "uuid", nullable: false),
                    ActorUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    ChangeType = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Changes = table.Column<string>(type: "jsonb", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_work_task_changes", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_work_task_changes_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_work_task_changes_work_tasks_OrganizationId_WorkTaskId",
                        columns: x => new { x.OrganizationId, x.WorkTaskId },
                        principalSchema: "hub_management",
                        principalTable: "work_tasks",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "work_task_comments",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    WorkTaskId = table.Column<Guid>(type: "uuid", nullable: false),
                    AuthorUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Body = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_work_task_comments", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_work_task_comments_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_work_task_comments_work_tasks_OrganizationId_WorkTaskId",
                        columns: x => new { x.OrganizationId, x.WorkTaskId },
                        principalSchema: "hub_management",
                        principalTable: "work_tasks",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "proposal_versions",
                schema: "hub_management",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uuid", nullable: false),
                    ProposalId = table.Column<Guid>(type: "uuid", nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    Amount = table.Column<decimal>(type: "numeric(24,8)", precision: 24, scale: 8, nullable: false),
                    Currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    DocumentId = table.Column<Guid>(type: "uuid", nullable: true),
                    AuthorUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Terms = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_proposal_versions", x => new { x.OrganizationId, x.Id });
                    table.ForeignKey(
                        name: "FK_proposal_versions_internal_files_OrganizationId_DocumentId",
                        columns: x => new { x.OrganizationId, x.DocumentId },
                        principalSchema: "hub_management",
                        principalTable: "internal_files",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_proposal_versions_organizations_OrganizationId",
                        column: x => x.OrganizationId,
                        principalSchema: "hub_management",
                        principalTable: "organizations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_proposal_versions_proposals_OrganizationId_ProposalId",
                        columns: x => new { x.OrganizationId, x.ProposalId },
                        principalSchema: "hub_management",
                        principalTable: "proposals",
                        principalColumns: new[] { "OrganizationId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "support_requests",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    UnitId = table.Column<Guid>(type: "uuid", nullable: true),
                    DiagnosticId = table.Column<Guid>(type: "uuid", nullable: true),
                    ImprovementPriorityId = table.Column<Guid>(type: "uuid", nullable: true),
                    RequestedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Status = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Context = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_support_requests", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_support_requests_business_units_TenantId_UnitId",
                        columns: x => new { x.TenantId, x.UnitId },
                        principalTable: "business_units",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_support_requests_diagnostics_TenantId_DiagnosticId",
                        columns: x => new { x.TenantId, x.DiagnosticId },
                        principalSchema: "hub_client",
                        principalTable: "diagnostics",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_support_requests_improvement_priorities_TenantId_Improvemen~",
                        columns: x => new { x.TenantId, x.ImprovementPriorityId },
                        principalSchema: "hub_client",
                        principalTable: "improvement_priorities",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_support_requests_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "action_changes",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    ActionItemId = table.Column<Guid>(type: "uuid", nullable: false),
                    ActorUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    ChangeType = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Changes = table.Column<string>(type: "jsonb", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_action_changes", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_action_changes_action_items_TenantId_ActionItemId",
                        columns: x => new { x.TenantId, x.ActionItemId },
                        principalSchema: "hub_client",
                        principalTable: "action_items",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_action_changes_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "action_evidence",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    ActionItemId = table.Column<Guid>(type: "uuid", nullable: false),
                    ClientFileId = table.Column<Guid>(type: "uuid", nullable: true),
                    Description = table.Column<string>(type: "text", nullable: false),
                    SubmittedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_action_evidence", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_action_evidence_action_items_TenantId_ActionItemId",
                        columns: x => new { x.TenantId, x.ActionItemId },
                        principalSchema: "hub_client",
                        principalTable: "action_items",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_action_evidence_client_files_TenantId_ClientFileId",
                        columns: x => new { x.TenantId, x.ClientFileId },
                        principalSchema: "hub_client",
                        principalTable: "client_files",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_action_evidence_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "alerts",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    AlertRuleId = table.Column<Guid>(type: "uuid", nullable: true),
                    ActionItemId = table.Column<Guid>(type: "uuid", nullable: true),
                    UnitId = table.Column<Guid>(type: "uuid", nullable: true),
                    Status = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Severity = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Title = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    ResolvedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_alerts", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_alerts_action_items_TenantId_ActionItemId",
                        columns: x => new { x.TenantId, x.ActionItemId },
                        principalSchema: "hub_client",
                        principalTable: "action_items",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_alerts_alert_rules_TenantId_AlertRuleId",
                        columns: x => new { x.TenantId, x.AlertRuleId },
                        principalSchema: "hub_client",
                        principalTable: "alert_rules",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_alerts_business_units_TenantId_UnitId",
                        columns: x => new { x.TenantId, x.UnitId },
                        principalTable: "business_units",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_alerts_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "client_comments",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    ActionItemId = table.Column<Guid>(type: "uuid", nullable: true),
                    GoalId = table.Column<Guid>(type: "uuid", nullable: true),
                    AuthorUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Body = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_client_comments", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_client_comments_action_items_TenantId_ActionItemId",
                        columns: x => new { x.TenantId, x.ActionItemId },
                        principalSchema: "hub_client",
                        principalTable: "action_items",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_client_comments_goals_TenantId_GoalId",
                        columns: x => new { x.TenantId, x.GoalId },
                        principalSchema: "hub_client",
                        principalTable: "goals",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_client_comments_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "missions",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    ActionItemId = table.Column<Guid>(type: "uuid", nullable: true),
                    Criterion = table.Column<string>(type: "jsonb", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_missions", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_missions_action_items_TenantId_ActionItemId",
                        columns: x => new { x.TenantId, x.ActionItemId },
                        principalSchema: "hub_client",
                        principalTable: "action_items",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_missions_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "support_request_messages",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    SupportRequestId = table.Column<Guid>(type: "uuid", nullable: false),
                    AuthorUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Body = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_support_request_messages", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_support_request_messages_support_requests_TenantId_SupportR~",
                        columns: x => new { x.TenantId, x.SupportRequestId },
                        principalSchema: "hub_client",
                        principalTable: "support_requests",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_support_request_messages_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "mission_assignments",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    MissionId = table.Column<Guid>(type: "uuid", nullable: false),
                    AssigneeUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    AssignedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    DueAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    Status = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_mission_assignments", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_mission_assignments_missions_TenantId_MissionId",
                        columns: x => new { x.TenantId, x.MissionId },
                        principalSchema: "hub_client",
                        principalTable: "missions",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_mission_assignments_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "mission_progress",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    MissionAssignmentId = table.Column<Guid>(type: "uuid", nullable: false),
                    ClientFileId = table.Column<Guid>(type: "uuid", nullable: true),
                    SubmittedByUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    ReviewedByUserId = table.Column<Guid>(type: "uuid", nullable: true),
                    Status = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    Notes = table.Column<string>(type: "text", nullable: true),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_mission_progress", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_mission_progress_client_files_TenantId_ClientFileId",
                        columns: x => new { x.TenantId, x.ClientFileId },
                        principalSchema: "hub_client",
                        principalTable: "client_files",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_mission_progress_mission_assignments_TenantId_MissionAssign~",
                        columns: x => new { x.TenantId, x.MissionAssignmentId },
                        principalSchema: "hub_client",
                        principalTable: "mission_assignments",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_mission_progress_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "xp_events",
                schema: "hub_client",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                    XpRuleVersionId = table.Column<Guid>(type: "uuid", nullable: false),
                    MissionAssignmentId = table.Column<Guid>(type: "uuid", nullable: true),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Points = table.Column<int>(type: "integer", nullable: false),
                    IdempotencyKey = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_xp_events", x => new { x.TenantId, x.Id });
                    table.ForeignKey(
                        name: "FK_xp_events_mission_assignments_TenantId_MissionAssignmentId",
                        columns: x => new { x.TenantId, x.MissionAssignmentId },
                        principalSchema: "hub_client",
                        principalTable: "mission_assignments",
                        principalColumns: new[] { "TenantId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_xp_events_tenants_TenantId",
                        column: x => x.TenantId,
                        principalTable: "tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_xp_events_xp_rule_versions_XpRuleVersionId",
                        column: x => x.XpRuleVersionId,
                        principalSchema: "hub_catalog",
                        principalTable: "xp_rule_versions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_achievements_Code",
                schema: "hub_catalog",
                table: "achievements",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_action_changes_TenantId_ActionItemId",
                schema: "hub_client",
                table: "action_changes",
                columns: new[] { "TenantId", "ActionItemId" });

            migrationBuilder.CreateIndex(
                name: "IX_action_evidence_TenantId_ActionItemId",
                schema: "hub_client",
                table: "action_evidence",
                columns: new[] { "TenantId", "ActionItemId" });

            migrationBuilder.CreateIndex(
                name: "IX_action_evidence_TenantId_ClientFileId",
                schema: "hub_client",
                table: "action_evidence",
                columns: new[] { "TenantId", "ClientFileId" });

            migrationBuilder.CreateIndex(
                name: "IX_action_items_DimensionId",
                schema: "hub_client",
                table: "action_items",
                column: "DimensionId");

            migrationBuilder.CreateIndex(
                name: "IX_action_items_TenantId_ActionPlanId",
                schema: "hub_client",
                table: "action_items",
                columns: new[] { "TenantId", "ActionPlanId" });

            migrationBuilder.CreateIndex(
                name: "IX_action_plans_TenantId_DiagnosticId",
                schema: "hub_client",
                table: "action_plans",
                columns: new[] { "TenantId", "DiagnosticId" });

            migrationBuilder.CreateIndex(
                name: "IX_action_plans_TenantId_GoalId",
                schema: "hub_client",
                table: "action_plans",
                columns: new[] { "TenantId", "GoalId" });

            migrationBuilder.CreateIndex(
                name: "IX_action_plans_TenantId_UnitId",
                schema: "hub_client",
                table: "action_plans",
                columns: new[] { "TenantId", "UnitId" });

            migrationBuilder.CreateIndex(
                name: "IX_ai_drafts_TenantId_AiRunId",
                schema: "hub_client",
                table: "ai_drafts",
                columns: new[] { "TenantId", "AiRunId" });

            migrationBuilder.CreateIndex(
                name: "IX_ai_runs_TenantId_DiagnosticId",
                schema: "hub_client",
                table: "ai_runs",
                columns: new[] { "TenantId", "DiagnosticId" });

            migrationBuilder.CreateIndex(
                name: "IX_alerts_TenantId_ActionItemId",
                schema: "hub_client",
                table: "alerts",
                columns: new[] { "TenantId", "ActionItemId" });

            migrationBuilder.CreateIndex(
                name: "IX_alerts_TenantId_AlertRuleId",
                schema: "hub_client",
                table: "alerts",
                columns: new[] { "TenantId", "AlertRuleId" });

            migrationBuilder.CreateIndex(
                name: "IX_alerts_TenantId_UnitId",
                schema: "hub_client",
                table: "alerts",
                columns: new[] { "TenantId", "UnitId" });

            migrationBuilder.CreateIndex(
                name: "IX_automation_executions_OrganizationId_AutomationRuleId_Idemp~",
                schema: "hub_management",
                table: "automation_executions",
                columns: new[] { "OrganizationId", "AutomationRuleId", "IdempotencyKey" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_capacity_declarations_OrganizationId_ConsultantId",
                schema: "hub_management",
                table: "capacity_declarations",
                columns: new[] { "OrganizationId", "ConsultantId" });

            migrationBuilder.CreateIndex(
                name: "IX_client_accounts_OrganizationId_TenantId",
                schema: "hub_management",
                table: "client_accounts",
                columns: new[] { "OrganizationId", "TenantId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_client_accounts_TenantId",
                schema: "hub_management",
                table: "client_accounts",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_client_comments_TenantId_ActionItemId",
                schema: "hub_client",
                table: "client_comments",
                columns: new[] { "TenantId", "ActionItemId" });

            migrationBuilder.CreateIndex(
                name: "IX_client_comments_TenantId_GoalId",
                schema: "hub_client",
                table: "client_comments",
                columns: new[] { "TenantId", "GoalId" });

            migrationBuilder.CreateIndex(
                name: "IX_client_employees_TenantId_UnitId",
                schema: "hub_client",
                table: "client_employees",
                columns: new[] { "TenantId", "UnitId" });

            migrationBuilder.CreateIndex(
                name: "IX_client_files_TenantId_UnitId",
                schema: "hub_client",
                table: "client_files",
                columns: new[] { "TenantId", "UnitId" });

            migrationBuilder.CreateIndex(
                name: "IX_client_onboarding_steps_OrganizationId_OnboardingId_Position",
                schema: "hub_management",
                table: "client_onboarding_steps",
                columns: new[] { "OrganizationId", "OnboardingId", "Position" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_client_onboardings_OrganizationId_ClientAccountId",
                schema: "hub_management",
                table: "client_onboardings",
                columns: new[] { "OrganizationId", "ClientAccountId" });

            migrationBuilder.CreateIndex(
                name: "IX_client_onboardings_OrganizationId_ContractId",
                schema: "hub_management",
                table: "client_onboardings",
                columns: new[] { "OrganizationId", "ContractId" });

            migrationBuilder.CreateIndex(
                name: "IX_client_products_TenantId_UnitId",
                schema: "hub_client",
                table: "client_products",
                columns: new[] { "TenantId", "UnitId" });

            migrationBuilder.CreateIndex(
                name: "IX_client_profiles_SegmentId",
                schema: "hub_client",
                table: "client_profiles",
                column: "SegmentId");

            migrationBuilder.CreateIndex(
                name: "IX_client_profiles_TenantId",
                schema: "hub_client",
                table: "client_profiles",
                column: "TenantId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_commercial_activities_OrganizationId_LeadId",
                schema: "hub_management",
                table: "commercial_activities",
                columns: new[] { "OrganizationId", "LeadId" });

            migrationBuilder.CreateIndex(
                name: "IX_commercial_activities_OrganizationId_OpportunityId",
                schema: "hub_management",
                table: "commercial_activities",
                columns: new[] { "OrganizationId", "OpportunityId" });

            migrationBuilder.CreateIndex(
                name: "IX_completion_requests_DimensionId",
                schema: "hub_client",
                table: "completion_requests",
                column: "DimensionId");

            migrationBuilder.CreateIndex(
                name: "IX_completion_requests_TenantId_DiagnosticId",
                schema: "hub_client",
                table: "completion_requests",
                columns: new[] { "TenantId", "DiagnosticId" });

            migrationBuilder.CreateIndex(
                name: "IX_consultant_assignments_OrganizationId_ClientAccountId",
                schema: "hub_management",
                table: "consultant_assignments",
                columns: new[] { "OrganizationId", "ClientAccountId" });

            migrationBuilder.CreateIndex(
                name: "IX_consultant_assignments_OrganizationId_ConsultantId",
                schema: "hub_management",
                table: "consultant_assignments",
                columns: new[] { "OrganizationId", "ConsultantId" });

            migrationBuilder.CreateIndex(
                name: "IX_consultant_assignments_OrganizationId_TeamId",
                schema: "hub_management",
                table: "consultant_assignments",
                columns: new[] { "OrganizationId", "TeamId" });

            migrationBuilder.CreateIndex(
                name: "IX_consultant_meetings_OrganizationId_ClientAccountId",
                schema: "hub_management",
                table: "consultant_meetings",
                columns: new[] { "OrganizationId", "ClientAccountId" });

            migrationBuilder.CreateIndex(
                name: "IX_consultant_meetings_OrganizationId_ConsultantId",
                schema: "hub_management",
                table: "consultant_meetings",
                columns: new[] { "OrganizationId", "ConsultantId" });

            migrationBuilder.CreateIndex(
                name: "IX_consultants_OrganizationId_UserId",
                schema: "hub_management",
                table: "consultants",
                columns: new[] { "OrganizationId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_contacts_OrganizationId_ClientAccountId",
                schema: "hub_management",
                table: "contacts",
                columns: new[] { "OrganizationId", "ClientAccountId" });

            migrationBuilder.CreateIndex(
                name: "IX_contacts_OrganizationId_ProspectCompanyId",
                schema: "hub_management",
                table: "contacts",
                columns: new[] { "OrganizationId", "ProspectCompanyId" });

            migrationBuilder.CreateIndex(
                name: "IX_contract_services_OrganizationId_ContractId_ServiceOffering~",
                schema: "hub_management",
                table: "contract_services",
                columns: new[] { "OrganizationId", "ContractId", "ServiceOfferingId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_contract_services_OrganizationId_ServiceOfferingId",
                schema: "hub_management",
                table: "contract_services",
                columns: new[] { "OrganizationId", "ServiceOfferingId" });

            migrationBuilder.CreateIndex(
                name: "IX_contracts_OrganizationId_ClientAccountId",
                schema: "hub_management",
                table: "contracts",
                columns: new[] { "OrganizationId", "ClientAccountId" });

            migrationBuilder.CreateIndex(
                name: "IX_contracts_OrganizationId_DocumentId",
                schema: "hub_management",
                table: "contracts",
                columns: new[] { "OrganizationId", "DocumentId" });

            migrationBuilder.CreateIndex(
                name: "IX_data_import_batches_TenantId_ClientFileId",
                schema: "hub_client",
                table: "data_import_batches",
                columns: new[] { "TenantId", "ClientFileId" });

            migrationBuilder.CreateIndex(
                name: "IX_data_import_batches_TenantId_UnitId",
                schema: "hub_client",
                table: "data_import_batches",
                columns: new[] { "TenantId", "UnitId" });

            migrationBuilder.CreateIndex(
                name: "IX_data_import_rows_TenantId_DataImportBatchId_RowNumber",
                schema: "hub_client",
                table: "data_import_rows",
                columns: new[] { "TenantId", "DataImportBatchId", "RowNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_diagnostic_answers_DiagnosticOptionId",
                schema: "hub_client",
                table: "diagnostic_answers",
                column: "DiagnosticOptionId");

            migrationBuilder.CreateIndex(
                name: "IX_diagnostic_answers_DiagnosticQuestionId",
                schema: "hub_client",
                table: "diagnostic_answers",
                column: "DiagnosticQuestionId");

            migrationBuilder.CreateIndex(
                name: "IX_diagnostic_answers_TenantId_DiagnosticId_DiagnosticQuestion~",
                schema: "hub_client",
                table: "diagnostic_answers",
                columns: new[] { "TenantId", "DiagnosticId", "DiagnosticQuestionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_diagnostic_evidence_TenantId_ClientFileId",
                schema: "hub_client",
                table: "diagnostic_evidence",
                columns: new[] { "TenantId", "ClientFileId" });

            migrationBuilder.CreateIndex(
                name: "IX_diagnostic_evidence_TenantId_DiagnosticAnswerId",
                schema: "hub_client",
                table: "diagnostic_evidence",
                columns: new[] { "TenantId", "DiagnosticAnswerId" });

            migrationBuilder.CreateIndex(
                name: "IX_diagnostic_evidence_TenantId_DiagnosticId",
                schema: "hub_client",
                table: "diagnostic_evidence",
                columns: new[] { "TenantId", "DiagnosticId" });

            migrationBuilder.CreateIndex(
                name: "IX_diagnostic_options_DiagnosticQuestionId_Position",
                schema: "hub_catalog",
                table: "diagnostic_options",
                columns: new[] { "DiagnosticQuestionId", "Position" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_diagnostic_questions_DiagnosticTemplateId_Position",
                schema: "hub_catalog",
                table: "diagnostic_questions",
                columns: new[] { "DiagnosticTemplateId", "Position" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_diagnostic_questions_DimensionId",
                schema: "hub_catalog",
                table: "diagnostic_questions",
                column: "DimensionId");

            migrationBuilder.CreateIndex(
                name: "IX_diagnostic_reviews_TenantId_DiagnosticId",
                schema: "hub_client",
                table: "diagnostic_reviews",
                columns: new[] { "TenantId", "DiagnosticId" });

            migrationBuilder.CreateIndex(
                name: "IX_diagnostic_runs_TenantId_DiagnosticId_IdempotencyKey",
                schema: "hub_client",
                table: "diagnostic_runs",
                columns: new[] { "TenantId", "DiagnosticId", "IdempotencyKey" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_diagnostic_templates_MethodologyVersionId",
                schema: "hub_catalog",
                table: "diagnostic_templates",
                column: "MethodologyVersionId");

            migrationBuilder.CreateIndex(
                name: "IX_diagnostic_templates_SegmentId",
                schema: "hub_catalog",
                table: "diagnostic_templates",
                column: "SegmentId");

            migrationBuilder.CreateIndex(
                name: "IX_diagnostics_DiagnosticTemplateId",
                schema: "hub_client",
                table: "diagnostics",
                column: "DiagnosticTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_diagnostics_TenantId_UnitId",
                schema: "hub_client",
                table: "diagnostics",
                columns: new[] { "TenantId", "UnitId" });

            migrationBuilder.CreateIndex(
                name: "IX_dimension_scores_DimensionId",
                schema: "hub_client",
                table: "dimension_scores",
                column: "DimensionId");

            migrationBuilder.CreateIndex(
                name: "IX_dimension_scores_TenantId_DiagnosticRunId_DimensionId",
                schema: "hub_client",
                table: "dimension_scores",
                columns: new[] { "TenantId", "DiagnosticRunId", "DimensionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_dimensions_Code",
                schema: "hub_catalog",
                table: "dimensions",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_external_references_OrganizationId_MigrationBatchId",
                schema: "hub_management",
                table: "external_references",
                columns: new[] { "OrganizationId", "MigrationBatchId" });

            migrationBuilder.CreateIndex(
                name: "IX_external_references_OrganizationId_Source_EntityType_Extern~",
                schema: "hub_management",
                table: "external_references",
                columns: new[] { "OrganizationId", "Source", "EntityType", "ExternalId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_feature_flags_Key",
                schema: "hub_catalog",
                table: "feature_flags",
                column: "Key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_goal_progress_TenantId_GoalId",
                schema: "hub_client",
                table: "goal_progress",
                columns: new[] { "TenantId", "GoalId" });

            migrationBuilder.CreateIndex(
                name: "IX_goal_progress_TenantId_MetricSnapshotId",
                schema: "hub_client",
                table: "goal_progress",
                columns: new[] { "TenantId", "MetricSnapshotId" });

            migrationBuilder.CreateIndex(
                name: "IX_goals_DimensionId",
                schema: "hub_client",
                table: "goals",
                column: "DimensionId");

            migrationBuilder.CreateIndex(
                name: "IX_goals_TenantId_DiagnosticId",
                schema: "hub_client",
                table: "goals",
                columns: new[] { "TenantId", "DiagnosticId" });

            migrationBuilder.CreateIndex(
                name: "IX_goals_TenantId_MetricDefinitionId",
                schema: "hub_client",
                table: "goals",
                columns: new[] { "TenantId", "MetricDefinitionId" });

            migrationBuilder.CreateIndex(
                name: "IX_goals_TenantId_UnitId",
                schema: "hub_client",
                table: "goals",
                columns: new[] { "TenantId", "UnitId" });

            migrationBuilder.CreateIndex(
                name: "IX_improvement_priorities_DimensionId",
                schema: "hub_client",
                table: "improvement_priorities",
                column: "DimensionId");

            migrationBuilder.CreateIndex(
                name: "IX_improvement_priorities_TenantId_DiagnosticRunId",
                schema: "hub_client",
                table: "improvement_priorities",
                columns: new[] { "TenantId", "DiagnosticRunId" });

            migrationBuilder.CreateIndex(
                name: "IX_improvement_priorities_TenantId_MetricSnapshotId",
                schema: "hub_client",
                table: "improvement_priorities",
                columns: new[] { "TenantId", "MetricSnapshotId" });

            migrationBuilder.CreateIndex(
                name: "IX_improvement_priorities_TenantId_RecommendationId",
                schema: "hub_client",
                table: "improvement_priorities",
                columns: new[] { "TenantId", "RecommendationId" });

            migrationBuilder.CreateIndex(
                name: "IX_improvement_priorities_TenantId_UnitId",
                schema: "hub_client",
                table: "improvement_priorities",
                columns: new[] { "TenantId", "UnitId" });

            migrationBuilder.CreateIndex(
                name: "IX_integration_accounts_TenantId_IntegrationConnectionId_Exter~",
                schema: "hub_client",
                table: "integration_accounts",
                columns: new[] { "TenantId", "IntegrationConnectionId", "ExternalAccountId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_integration_accounts_TenantId_UnitId",
                schema: "hub_client",
                table: "integration_accounts",
                columns: new[] { "TenantId", "UnitId" });

            migrationBuilder.CreateIndex(
                name: "IX_integration_credential_references_TenantId_IntegrationConne~",
                schema: "hub_client",
                table: "integration_credential_references",
                columns: new[] { "TenantId", "IntegrationConnectionId" });

            migrationBuilder.CreateIndex(
                name: "IX_intelligence_links_DimensionId",
                schema: "hub_management",
                table: "intelligence_links",
                column: "DimensionId");

            migrationBuilder.CreateIndex(
                name: "IX_intelligence_links_OrganizationId_ProjectId",
                schema: "hub_management",
                table: "intelligence_links",
                columns: new[] { "OrganizationId", "ProjectId" });

            migrationBuilder.CreateIndex(
                name: "IX_intelligence_links_OrganizationId_WorkTaskId",
                schema: "hub_management",
                table: "intelligence_links",
                columns: new[] { "OrganizationId", "WorkTaskId" });

            migrationBuilder.CreateIndex(
                name: "IX_intelligence_links_TenantId_ActionPlanId",
                schema: "hub_management",
                table: "intelligence_links",
                columns: new[] { "TenantId", "ActionPlanId" });

            migrationBuilder.CreateIndex(
                name: "IX_intelligence_links_TenantId_DiagnosticId",
                schema: "hub_management",
                table: "intelligence_links",
                columns: new[] { "TenantId", "DiagnosticId" });

            migrationBuilder.CreateIndex(
                name: "IX_intelligence_links_TenantId_GoalId",
                schema: "hub_management",
                table: "intelligence_links",
                columns: new[] { "TenantId", "GoalId" });

            migrationBuilder.CreateIndex(
                name: "IX_intelligence_links_TenantId_MetricDefinitionId",
                schema: "hub_management",
                table: "intelligence_links",
                columns: new[] { "TenantId", "MetricDefinitionId" });

            migrationBuilder.CreateIndex(
                name: "IX_intelligence_links_TenantId_UnitId",
                schema: "hub_management",
                table: "intelligence_links",
                columns: new[] { "TenantId", "UnitId" });

            migrationBuilder.CreateIndex(
                name: "IX_leads_OrganizationId_ContactId",
                schema: "hub_management",
                table: "leads",
                columns: new[] { "OrganizationId", "ContactId" });

            migrationBuilder.CreateIndex(
                name: "IX_leads_OrganizationId_ProspectCompanyId",
                schema: "hub_management",
                table: "leads",
                columns: new[] { "OrganizationId", "ProspectCompanyId" });

            migrationBuilder.CreateIndex(
                name: "IX_meeting_notes_OrganizationId_MeetingId",
                schema: "hub_management",
                table: "meeting_notes",
                columns: new[] { "OrganizationId", "MeetingId" });

            migrationBuilder.CreateIndex(
                name: "IX_methodology_criteria_DimensionId",
                schema: "hub_catalog",
                table: "methodology_criteria",
                column: "DimensionId");

            migrationBuilder.CreateIndex(
                name: "IX_methodology_criteria_MethodologyVersionId",
                schema: "hub_catalog",
                table: "methodology_criteria",
                column: "MethodologyVersionId");

            migrationBuilder.CreateIndex(
                name: "IX_methodology_dimensions_DimensionId",
                schema: "hub_catalog",
                table: "methodology_dimensions",
                column: "DimensionId");

            migrationBuilder.CreateIndex(
                name: "IX_methodology_dimensions_MethodologyVersionId_DimensionId",
                schema: "hub_catalog",
                table: "methodology_dimensions",
                columns: new[] { "MethodologyVersionId", "DimensionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_methodology_versions_Code",
                schema: "hub_catalog",
                table: "methodology_versions",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_metric_definitions_DimensionId",
                schema: "hub_client",
                table: "metric_definitions",
                column: "DimensionId");

            migrationBuilder.CreateIndex(
                name: "IX_metric_definitions_TenantId_Code",
                schema: "hub_client",
                table: "metric_definitions",
                columns: new[] { "TenantId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_metric_snapshots_TenantId_DataImportRowId",
                schema: "hub_client",
                table: "metric_snapshots",
                columns: new[] { "TenantId", "DataImportRowId" });

            migrationBuilder.CreateIndex(
                name: "IX_metric_snapshots_TenantId_MetricDefinitionId",
                schema: "hub_client",
                table: "metric_snapshots",
                columns: new[] { "TenantId", "MetricDefinitionId" });

            migrationBuilder.CreateIndex(
                name: "IX_metric_snapshots_TenantId_SourceEntityId",
                schema: "hub_client",
                table: "metric_snapshots",
                columns: new[] { "TenantId", "SourceEntityId" });

            migrationBuilder.CreateIndex(
                name: "IX_metric_snapshots_TenantId_UnitId",
                schema: "hub_client",
                table: "metric_snapshots",
                columns: new[] { "TenantId", "UnitId" });

            migrationBuilder.CreateIndex(
                name: "IX_migration_rows_OrganizationId_MigrationBatchId_RowNumber",
                schema: "hub_management",
                table: "migration_rows",
                columns: new[] { "OrganizationId", "MigrationBatchId", "RowNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_milestones_OrganizationId_ProjectId",
                schema: "hub_management",
                table: "milestones",
                columns: new[] { "OrganizationId", "ProjectId" });

            migrationBuilder.CreateIndex(
                name: "IX_mission_assignments_TenantId_MissionId",
                schema: "hub_client",
                table: "mission_assignments",
                columns: new[] { "TenantId", "MissionId" });

            migrationBuilder.CreateIndex(
                name: "IX_mission_progress_TenantId_ClientFileId",
                schema: "hub_client",
                table: "mission_progress",
                columns: new[] { "TenantId", "ClientFileId" });

            migrationBuilder.CreateIndex(
                name: "IX_mission_progress_TenantId_MissionAssignmentId",
                schema: "hub_client",
                table: "mission_progress",
                columns: new[] { "TenantId", "MissionAssignmentId" });

            migrationBuilder.CreateIndex(
                name: "IX_missions_TenantId_ActionItemId",
                schema: "hub_client",
                table: "missions",
                columns: new[] { "TenantId", "ActionItemId" });

            migrationBuilder.CreateIndex(
                name: "IX_notification_deliveries_TenantId_NotificationId",
                schema: "hub_client",
                table: "notification_deliveries",
                columns: new[] { "TenantId", "NotificationId" });

            migrationBuilder.CreateIndex(
                name: "IX_onboarding_progress_TenantId_UnitId",
                schema: "hub_client",
                table: "onboarding_progress",
                columns: new[] { "TenantId", "UnitId" });

            migrationBuilder.CreateIndex(
                name: "IX_opportunities_OrganizationId_LeadId",
                schema: "hub_management",
                table: "opportunities",
                columns: new[] { "OrganizationId", "LeadId" });

            migrationBuilder.CreateIndex(
                name: "IX_opportunities_OrganizationId_PipelineId",
                schema: "hub_management",
                table: "opportunities",
                columns: new[] { "OrganizationId", "PipelineId" });

            migrationBuilder.CreateIndex(
                name: "IX_opportunities_OrganizationId_PipelineStageId",
                schema: "hub_management",
                table: "opportunities",
                columns: new[] { "OrganizationId", "PipelineStageId" });

            migrationBuilder.CreateIndex(
                name: "IX_opportunities_OrganizationId_ProspectCompanyId",
                schema: "hub_management",
                table: "opportunities",
                columns: new[] { "OrganizationId", "ProspectCompanyId" });

            migrationBuilder.CreateIndex(
                name: "IX_opportunity_contacts_OrganizationId_ContactId",
                schema: "hub_management",
                table: "opportunity_contacts",
                columns: new[] { "OrganizationId", "ContactId" });

            migrationBuilder.CreateIndex(
                name: "IX_opportunity_contacts_OrganizationId_OpportunityId_ContactId",
                schema: "hub_management",
                table: "opportunity_contacts",
                columns: new[] { "OrganizationId", "OpportunityId", "ContactId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_opportunity_conversions_OrganizationId_ClientAccountId",
                schema: "hub_management",
                table: "opportunity_conversions",
                columns: new[] { "OrganizationId", "ClientAccountId" });

            migrationBuilder.CreateIndex(
                name: "IX_opportunity_conversions_OrganizationId_ContractId",
                schema: "hub_management",
                table: "opportunity_conversions",
                columns: new[] { "OrganizationId", "ContractId" });

            migrationBuilder.CreateIndex(
                name: "IX_opportunity_conversions_OrganizationId_IdempotencyKey",
                schema: "hub_management",
                table: "opportunity_conversions",
                columns: new[] { "OrganizationId", "IdempotencyKey" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_opportunity_conversions_OrganizationId_OnboardingId",
                schema: "hub_management",
                table: "opportunity_conversions",
                columns: new[] { "OrganizationId", "OnboardingId" });

            migrationBuilder.CreateIndex(
                name: "IX_opportunity_conversions_OrganizationId_OpportunityId",
                schema: "hub_management",
                table: "opportunity_conversions",
                columns: new[] { "OrganizationId", "OpportunityId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_opportunity_stage_changes_OrganizationId_FromStageId",
                schema: "hub_management",
                table: "opportunity_stage_changes",
                columns: new[] { "OrganizationId", "FromStageId" });

            migrationBuilder.CreateIndex(
                name: "IX_opportunity_stage_changes_OrganizationId_OpportunityId",
                schema: "hub_management",
                table: "opportunity_stage_changes",
                columns: new[] { "OrganizationId", "OpportunityId" });

            migrationBuilder.CreateIndex(
                name: "IX_opportunity_stage_changes_OrganizationId_ToStageId",
                schema: "hub_management",
                table: "opportunity_stage_changes",
                columns: new[] { "OrganizationId", "ToStageId" });

            migrationBuilder.CreateIndex(
                name: "IX_organizations_Slug",
                schema: "hub_management",
                table: "organizations",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_pipeline_stages_OrganizationId_PipelineId",
                schema: "hub_management",
                table: "pipeline_stages",
                columns: new[] { "OrganizationId", "PipelineId" });

            migrationBuilder.CreateIndex(
                name: "IX_portfolio_health_records_OrganizationId_ClientAccountId",
                schema: "hub_management",
                table: "portfolio_health_records",
                columns: new[] { "OrganizationId", "ClientAccountId" });

            migrationBuilder.CreateIndex(
                name: "IX_projects_OrganizationId_ClientAccountId",
                schema: "hub_management",
                table: "projects",
                columns: new[] { "OrganizationId", "ClientAccountId" });

            migrationBuilder.CreateIndex(
                name: "IX_projects_OrganizationId_ContractId",
                schema: "hub_management",
                table: "projects",
                columns: new[] { "OrganizationId", "ContractId" });

            migrationBuilder.CreateIndex(
                name: "IX_projects_OrganizationId_TeamId",
                schema: "hub_management",
                table: "projects",
                columns: new[] { "OrganizationId", "TeamId" });

            migrationBuilder.CreateIndex(
                name: "IX_proposal_versions_OrganizationId_DocumentId",
                schema: "hub_management",
                table: "proposal_versions",
                columns: new[] { "OrganizationId", "DocumentId" });

            migrationBuilder.CreateIndex(
                name: "IX_proposal_versions_OrganizationId_ProposalId_Version",
                schema: "hub_management",
                table: "proposal_versions",
                columns: new[] { "OrganizationId", "ProposalId", "Version" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_proposals_OrganizationId_OpportunityId",
                schema: "hub_management",
                table: "proposals",
                columns: new[] { "OrganizationId", "OpportunityId" });

            migrationBuilder.CreateIndex(
                name: "IX_recommendations_DimensionId",
                schema: "hub_client",
                table: "recommendations",
                column: "DimensionId");

            migrationBuilder.CreateIndex(
                name: "IX_recommendations_TenantId_DiagnosticRunId",
                schema: "hub_client",
                table: "recommendations",
                columns: new[] { "TenantId", "DiagnosticRunId" });

            migrationBuilder.CreateIndex(
                name: "IX_recurrence_occurrences_OrganizationId_ProjectId",
                schema: "hub_management",
                table: "recurrence_occurrences",
                columns: new[] { "OrganizationId", "ProjectId" });

            migrationBuilder.CreateIndex(
                name: "IX_recurrence_occurrences_OrganizationId_RecurrenceId_Schedule~",
                schema: "hub_management",
                table: "recurrence_occurrences",
                columns: new[] { "OrganizationId", "RecurrenceId", "ScheduledAt" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_recurrence_occurrences_OrganizationId_WorkTaskId",
                schema: "hub_management",
                table: "recurrence_occurrences",
                columns: new[] { "OrganizationId", "WorkTaskId" });

            migrationBuilder.CreateIndex(
                name: "IX_recurrences_OrganizationId_WorkTemplateVersionId",
                schema: "hub_management",
                table: "recurrences",
                columns: new[] { "OrganizationId", "WorkTemplateVersionId" });

            migrationBuilder.CreateIndex(
                name: "IX_retention_policies_TenantId_Name_Version",
                schema: "hub_client",
                table: "retention_policies",
                columns: new[] { "TenantId", "Name", "Version" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_retention_runs_TenantId_RetentionPolicyId",
                schema: "hub_client",
                table: "retention_runs",
                columns: new[] { "TenantId", "RetentionPolicyId" });

            migrationBuilder.CreateIndex(
                name: "IX_segments_Name",
                schema: "hub_catalog",
                table: "segments",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_source_entities_TenantId_IntegrationAccountId_EntityType_Ex~",
                schema: "hub_client",
                table: "source_entities",
                columns: new[] { "TenantId", "IntegrationAccountId", "EntityType", "ExternalId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_source_entities_TenantId_SourceEventId",
                schema: "hub_client",
                table: "source_entities",
                columns: new[] { "TenantId", "SourceEventId" });

            migrationBuilder.CreateIndex(
                name: "IX_source_events_TenantId_IntegrationConnectionId_ExternalEven~",
                schema: "hub_client",
                table: "source_events",
                columns: new[] { "TenantId", "IntegrationConnectionId", "ExternalEventId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_source_events_TenantId_SyncJobId",
                schema: "hub_client",
                table: "source_events",
                columns: new[] { "TenantId", "SyncJobId" });

            migrationBuilder.CreateIndex(
                name: "IX_staff_capabilities_Code",
                schema: "hub_catalog",
                table: "staff_capabilities",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_staff_memberships_OrganizationId_RoleId",
                schema: "hub_management",
                table: "staff_memberships",
                columns: new[] { "OrganizationId", "RoleId" });

            migrationBuilder.CreateIndex(
                name: "IX_staff_memberships_UserId",
                schema: "hub_management",
                table: "staff_memberships",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_staff_role_capabilities_OrganizationId_StaffRoleId_StaffCap~",
                schema: "hub_management",
                table: "staff_role_capabilities",
                columns: new[] { "OrganizationId", "StaffRoleId", "StaffCapabilityId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_staff_role_capabilities_StaffCapabilityId",
                schema: "hub_management",
                table: "staff_role_capabilities",
                column: "StaffCapabilityId");

            migrationBuilder.CreateIndex(
                name: "IX_staff_roles_OrganizationId_Code",
                schema: "hub_management",
                table: "staff_roles",
                columns: new[] { "OrganizationId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_subscription_plan_versions_SubscriptionPlanId_Version",
                schema: "hub_catalog",
                table: "subscription_plan_versions",
                columns: new[] { "SubscriptionPlanId", "Version" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_subscription_plans_Code",
                schema: "hub_catalog",
                table: "subscription_plans",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_subscription_requests_RequestedPlanVersionId",
                schema: "hub_client",
                table: "subscription_requests",
                column: "RequestedPlanVersionId");

            migrationBuilder.CreateIndex(
                name: "IX_subscription_requests_TenantId_TenantSubscriptionId",
                schema: "hub_client",
                table: "subscription_requests",
                columns: new[] { "TenantId", "TenantSubscriptionId" });

            migrationBuilder.CreateIndex(
                name: "IX_support_request_messages_TenantId_SupportRequestId",
                schema: "hub_client",
                table: "support_request_messages",
                columns: new[] { "TenantId", "SupportRequestId" });

            migrationBuilder.CreateIndex(
                name: "IX_support_requests_TenantId_DiagnosticId",
                schema: "hub_client",
                table: "support_requests",
                columns: new[] { "TenantId", "DiagnosticId" });

            migrationBuilder.CreateIndex(
                name: "IX_support_requests_TenantId_ImprovementPriorityId",
                schema: "hub_client",
                table: "support_requests",
                columns: new[] { "TenantId", "ImprovementPriorityId" });

            migrationBuilder.CreateIndex(
                name: "IX_support_requests_TenantId_UnitId",
                schema: "hub_client",
                table: "support_requests",
                columns: new[] { "TenantId", "UnitId" });

            migrationBuilder.CreateIndex(
                name: "IX_sync_jobs_TenantId_IntegrationConnectionId_IdempotencyKey",
                schema: "hub_client",
                table: "sync_jobs",
                columns: new[] { "TenantId", "IntegrationConnectionId", "IdempotencyKey" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_system_settings_Key",
                schema: "hub_catalog",
                table: "system_settings",
                column: "Key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_team_members_OrganizationId_TeamId_UserId",
                schema: "hub_management",
                table: "team_members",
                columns: new[] { "OrganizationId", "TeamId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_teams_OrganizationId_Name",
                schema: "hub_management",
                table: "teams",
                columns: new[] { "OrganizationId", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tenant_subscriptions_SubscriptionPlanVersionId",
                schema: "hub_client",
                table: "tenant_subscriptions",
                column: "SubscriptionPlanVersionId");

            migrationBuilder.CreateIndex(
                name: "IX_user_achievements_AchievementId",
                schema: "hub_client",
                table: "user_achievements",
                column: "AchievementId");

            migrationBuilder.CreateIndex(
                name: "IX_user_achievements_TenantId_UserId_AchievementId",
                schema: "hub_client",
                table: "user_achievements",
                columns: new[] { "TenantId", "UserId", "AchievementId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_user_streaks_TenantId_UserId_Kind",
                schema: "hub_client",
                table: "user_streaks",
                columns: new[] { "TenantId", "UserId", "Kind" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_work_checklist_items_OrganizationId_WorkTaskId",
                schema: "hub_management",
                table: "work_checklist_items",
                columns: new[] { "OrganizationId", "WorkTaskId" });

            migrationBuilder.CreateIndex(
                name: "IX_work_shares_OrganizationId_WorkTaskId",
                schema: "hub_management",
                table: "work_shares",
                columns: new[] { "OrganizationId", "WorkTaskId" });

            migrationBuilder.CreateIndex(
                name: "IX_work_shares_TenantId",
                schema: "hub_management",
                table: "work_shares",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_work_task_attachments_OrganizationId_InternalFileId",
                schema: "hub_management",
                table: "work_task_attachments",
                columns: new[] { "OrganizationId", "InternalFileId" });

            migrationBuilder.CreateIndex(
                name: "IX_work_task_attachments_OrganizationId_WorkTaskId",
                schema: "hub_management",
                table: "work_task_attachments",
                columns: new[] { "OrganizationId", "WorkTaskId" });

            migrationBuilder.CreateIndex(
                name: "IX_work_task_changes_OrganizationId_WorkTaskId",
                schema: "hub_management",
                table: "work_task_changes",
                columns: new[] { "OrganizationId", "WorkTaskId" });

            migrationBuilder.CreateIndex(
                name: "IX_work_task_comments_OrganizationId_WorkTaskId",
                schema: "hub_management",
                table: "work_task_comments",
                columns: new[] { "OrganizationId", "WorkTaskId" });

            migrationBuilder.CreateIndex(
                name: "IX_work_tasks_OrganizationId_MilestoneId",
                schema: "hub_management",
                table: "work_tasks",
                columns: new[] { "OrganizationId", "MilestoneId" });

            migrationBuilder.CreateIndex(
                name: "IX_work_tasks_OrganizationId_ParentTaskId",
                schema: "hub_management",
                table: "work_tasks",
                columns: new[] { "OrganizationId", "ParentTaskId" });

            migrationBuilder.CreateIndex(
                name: "IX_work_tasks_OrganizationId_ProjectId",
                schema: "hub_management",
                table: "work_tasks",
                columns: new[] { "OrganizationId", "ProjectId" });

            migrationBuilder.CreateIndex(
                name: "IX_work_template_versions_OrganizationId_WorkTemplateId_Version",
                schema: "hub_management",
                table: "work_template_versions",
                columns: new[] { "OrganizationId", "WorkTemplateId", "Version" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_xp_events_TenantId_IdempotencyKey",
                schema: "hub_client",
                table: "xp_events",
                columns: new[] { "TenantId", "IdempotencyKey" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_xp_events_TenantId_MissionAssignmentId",
                schema: "hub_client",
                table: "xp_events",
                columns: new[] { "TenantId", "MissionAssignmentId" });

            migrationBuilder.CreateIndex(
                name: "IX_xp_events_XpRuleVersionId",
                schema: "hub_client",
                table: "xp_events",
                column: "XpRuleVersionId");

            migrationBuilder.CreateIndex(
                name: "IX_xp_rule_versions_Code_Version",
                schema: "hub_catalog",
                table: "xp_rule_versions",
                columns: new[] { "Code", "Version" },
                unique: true);

            migrationBuilder.Sql(TenantSecuritySql.LoadBusinessDomain());
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "action_changes",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "action_evidence",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "ai_drafts",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "alerts",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "automation_executions",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "capacity_declarations",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "client_comments",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "client_employees",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "client_onboarding_steps",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "client_products",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "client_profiles",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "commercial_activities",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "completion_requests",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "consultant_assignments",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "contract_services",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "data_processing_records",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "diagnostic_evidence",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "diagnostic_reviews",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "dimension_scores",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "external_references",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "feature_flags",
                schema: "hub_catalog");

            migrationBuilder.DropTable(
                name: "goal_progress",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "integration_credential_references",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "intelligence_links",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "internal_audit_events",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "meeting_notes",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "methodology_criteria",
                schema: "hub_catalog");

            migrationBuilder.DropTable(
                name: "methodology_dimensions",
                schema: "hub_catalog");

            migrationBuilder.DropTable(
                name: "migration_rows",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "mission_progress",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "notification_deliveries",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "onboarding_progress",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "opportunity_contacts",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "opportunity_conversions",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "opportunity_stage_changes",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "portfolio_health_records",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "privacy_requests",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "proposal_versions",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "recurrence_occurrences",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "retention_runs",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "security_incidents",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "staff_memberships",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "staff_role_capabilities",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "subscription_requests",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "support_request_messages",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "system_settings",
                schema: "hub_catalog");

            migrationBuilder.DropTable(
                name: "team_members",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "user_achievements",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "user_streaks",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "work_checklist_items",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "work_shares",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "work_task_attachments",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "work_task_changes",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "work_task_comments",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "xp_events",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "xp_levels",
                schema: "hub_catalog");

            migrationBuilder.DropTable(
                name: "ai_runs",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "alert_rules",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "automation_rules",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "service_offerings",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "diagnostic_answers",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "consultant_meetings",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "migration_batches",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "notifications",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "client_onboardings",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "proposals",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "recurrences",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "retention_policies",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "staff_capabilities",
                schema: "hub_catalog");

            migrationBuilder.DropTable(
                name: "staff_roles",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "tenant_subscriptions",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "support_requests",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "achievements",
                schema: "hub_catalog");

            migrationBuilder.DropTable(
                name: "work_tasks",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "mission_assignments",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "xp_rule_versions",
                schema: "hub_catalog");

            migrationBuilder.DropTable(
                name: "diagnostic_options",
                schema: "hub_catalog");

            migrationBuilder.DropTable(
                name: "consultants",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "opportunities",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "work_template_versions",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "subscription_plan_versions",
                schema: "hub_catalog");

            migrationBuilder.DropTable(
                name: "improvement_priorities",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "milestones",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "missions",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "diagnostic_questions",
                schema: "hub_catalog");

            migrationBuilder.DropTable(
                name: "leads",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "pipeline_stages",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "work_templates",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "subscription_plans",
                schema: "hub_catalog");

            migrationBuilder.DropTable(
                name: "metric_snapshots",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "recommendations",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "projects",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "action_items",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "contacts",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "pipelines",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "data_import_rows",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "source_entities",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "diagnostic_runs",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "contracts",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "teams",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "action_plans",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "prospect_companies",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "data_import_batches",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "integration_accounts",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "source_events",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "client_accounts",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "internal_files",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "goals",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "client_files",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "sync_jobs",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "organizations",
                schema: "hub_management");

            migrationBuilder.DropTable(
                name: "diagnostics",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "metric_definitions",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "integration_connections",
                schema: "hub_client");

            migrationBuilder.DropTable(
                name: "diagnostic_templates",
                schema: "hub_catalog");

            migrationBuilder.DropTable(
                name: "dimensions",
                schema: "hub_catalog");

            migrationBuilder.DropTable(
                name: "methodology_versions",
                schema: "hub_catalog");

            migrationBuilder.DropTable(
                name: "segments",
                schema: "hub_catalog");
        }
    }
}
