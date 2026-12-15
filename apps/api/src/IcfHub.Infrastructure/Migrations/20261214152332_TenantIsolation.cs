using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IcfHub.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class TenantIsolation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Refuse inconsistent legacy shadow links rather than silently discarding them.
            migrationBuilder.Sql("""
                DO $migration$ BEGIN
                  IF EXISTS (SELECT 1 FROM membership_units WHERE
                    ("MembershipTenantId" IS NOT NULL AND "MembershipTenantId" <> "TenantId") OR
                    ("MembershipUserId" IS NOT NULL AND "MembershipUserId" <> "UserId")) OR
                    EXISTS (SELECT 1 FROM invitation_unit_scopes WHERE
                      "AccessInvitationId" IS NOT NULL AND "AccessInvitationId" <> "InvitationId") THEN
                    RAISE EXCEPTION 'Inconsistent legacy access scopes require reconciliation before TenantIsolation';
                  END IF;
                END $migration$;
                """);
            migrationBuilder.DropForeignKey(
                name: "FK_invitation_unit_scopes_access_invitations_AccessInvitationId",
                table: "invitation_unit_scopes");

            migrationBuilder.DropForeignKey(
                name: "FK_membership_units_memberships_MembershipTenantId_MembershipU~",
                table: "membership_units");

            migrationBuilder.DropIndex(
                name: "IX_membership_units_MembershipTenantId_MembershipUserId",
                table: "membership_units");

            migrationBuilder.DropIndex(
                name: "IX_invitation_unit_scopes_AccessInvitationId",
                table: "invitation_unit_scopes");

            migrationBuilder.DropColumn(
                name: "MembershipTenantId",
                table: "membership_units");

            migrationBuilder.DropColumn(
                name: "MembershipUserId",
                table: "membership_units");

            migrationBuilder.DropColumn(
                name: "AccessInvitationId",
                table: "invitation_unit_scopes");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_business_units_TenantId_Id",
                table: "business_units",
                columns: new[] { "TenantId", "Id" });

            migrationBuilder.AddUniqueConstraint(
                name: "AK_access_invitations_TenantId_Id",
                table: "access_invitations",
                columns: new[] { "TenantId", "Id" });

            migrationBuilder.CreateIndex(
                name: "IX_invitation_unit_scopes_TenantId_InvitationId",
                table: "invitation_unit_scopes",
                columns: new[] { "TenantId", "InvitationId" });

            migrationBuilder.AddForeignKey(
                name: "FK_invitation_unit_scopes_access_invitations_TenantId_Invitati~",
                table: "invitation_unit_scopes",
                columns: new[] { "TenantId", "InvitationId" },
                principalTable: "access_invitations",
                principalColumns: new[] { "TenantId", "Id" },
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_invitation_unit_scopes_business_units_TenantId_UnitId",
                table: "invitation_unit_scopes",
                columns: new[] { "TenantId", "UnitId" },
                principalTable: "business_units",
                principalColumns: new[] { "TenantId", "Id" },
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_membership_units_business_units_TenantId_UnitId",
                table: "membership_units",
                columns: new[] { "TenantId", "UnitId" },
                principalTable: "business_units",
                principalColumns: new[] { "TenantId", "Id" },
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_membership_units_memberships_TenantId_UserId",
                table: "membership_units",
                columns: new[] { "TenantId", "UserId" },
                principalTable: "memberships",
                principalColumns: new[] { "TenantId", "UserId" },
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.Sql(TenantSecuritySql.Load());
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(TenantSecuritySql.Revert);
            migrationBuilder.DropForeignKey(
                name: "FK_invitation_unit_scopes_access_invitations_TenantId_Invitati~",
                table: "invitation_unit_scopes");

            migrationBuilder.DropForeignKey(
                name: "FK_invitation_unit_scopes_business_units_TenantId_UnitId",
                table: "invitation_unit_scopes");

            migrationBuilder.DropForeignKey(
                name: "FK_membership_units_business_units_TenantId_UnitId",
                table: "membership_units");

            migrationBuilder.DropForeignKey(
                name: "FK_membership_units_memberships_TenantId_UserId",
                table: "membership_units");

            migrationBuilder.DropIndex(
                name: "IX_invitation_unit_scopes_TenantId_InvitationId",
                table: "invitation_unit_scopes");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_business_units_TenantId_Id",
                table: "business_units");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_access_invitations_TenantId_Id",
                table: "access_invitations");

            migrationBuilder.AddColumn<Guid>(
                name: "MembershipTenantId",
                table: "membership_units",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "MembershipUserId",
                table: "membership_units",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "AccessInvitationId",
                table: "invitation_unit_scopes",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_membership_units_MembershipTenantId_MembershipUserId",
                table: "membership_units",
                columns: new[] { "MembershipTenantId", "MembershipUserId" });

            migrationBuilder.CreateIndex(
                name: "IX_invitation_unit_scopes_AccessInvitationId",
                table: "invitation_unit_scopes",
                column: "AccessInvitationId");

            migrationBuilder.Sql("""
                UPDATE membership_units SET "MembershipTenantId" = "TenantId", "MembershipUserId" = "UserId";
                UPDATE invitation_unit_scopes SET "AccessInvitationId" = "InvitationId";
                """);

            migrationBuilder.AddForeignKey(
                name: "FK_invitation_unit_scopes_access_invitations_AccessInvitationId",
                table: "invitation_unit_scopes",
                column: "AccessInvitationId",
                principalTable: "access_invitations",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_membership_units_memberships_MembershipTenantId_MembershipU~",
                table: "membership_units",
                columns: new[] { "MembershipTenantId", "MembershipUserId" },
                principalTable: "memberships",
                principalColumns: new[] { "TenantId", "UserId" });
        }
    }
}
