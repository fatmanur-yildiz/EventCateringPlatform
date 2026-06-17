using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Catering.Mvc.Migrations
{
    /// <inheritdoc />
    public partial class AddAgreementApprovalToOrders : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AgreementAccepted",
                table: "Orders",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "AgreementAcceptedAt",
                table: "Orders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AgreementApprovalCode",
                table: "Orders",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AgreementAccepted",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "AgreementAcceptedAt",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "AgreementApprovalCode",
                table: "Orders");
        }
    }
}
