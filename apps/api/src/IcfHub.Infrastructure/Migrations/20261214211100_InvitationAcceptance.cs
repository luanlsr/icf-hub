using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IcfHub.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InvitationAcceptance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "AcceptedAt",
                table: "access_invitations",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "AcceptedByUserId",
                table: "access_invitations",
                type: "uuid",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AcceptedAt",
                table: "access_invitations");

            migrationBuilder.DropColumn(
                name: "AcceptedByUserId",
                table: "access_invitations");
        }
    }
}
