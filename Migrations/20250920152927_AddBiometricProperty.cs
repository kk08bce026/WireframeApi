using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WireframeApi.Migrations
{
    /// <inheritdoc />
    public partial class AddBiometricProperty : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsBiometricEnabled",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsBiometricEnabled",
                table: "Users");
        }
    }
}
