using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WireframeApi.Migrations
{
    /// <inheritdoc />
    public partial class AddPrivacyPolicyFieldsToUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "HasAgreedToPrivacyPolicy",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "PrivacyPolicyAgreedAt",
                table: "Users",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HasAgreedToPrivacyPolicy",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "PrivacyPolicyAgreedAt",
                table: "Users");
        }
    }
}
