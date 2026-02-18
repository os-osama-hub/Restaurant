using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Restaurant.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreatesyscontact : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SystemSettingContactUsAddress",
                table: "SystemSetting",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SystemSettingContactUsEmail",
                table: "SystemSetting",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SystemSettingContactUsPhone",
                table: "SystemSetting",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SystemSettingContactUsPhone2",
                table: "SystemSetting",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SystemSettingContactUsAddress",
                table: "SystemSetting");

            migrationBuilder.DropColumn(
                name: "SystemSettingContactUsEmail",
                table: "SystemSetting");

            migrationBuilder.DropColumn(
                name: "SystemSettingContactUsPhone",
                table: "SystemSetting");

            migrationBuilder.DropColumn(
                name: "SystemSettingContactUsPhone2",
                table: "SystemSetting");
        }
    }
}
