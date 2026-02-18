using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Restaurant.Migrations
{
    /// <inheritdoc />
    public partial class newdbdr : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SystemSettingWhatPeopleSayDesc",
                table: "SystemSetting");

            migrationBuilder.DropColumn(
                name: "SystemSettingWhatPeopleSayImageUrl",
                table: "SystemSetting");

            migrationBuilder.CreateTable(
                name: "MasterWhatPeopleSay",
                columns: table => new
                {
                    MasterWhatPeopleSayId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MasterWhatPeopleSayDesc = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MasterWhatPeopleSayImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    CreateId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EditId = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EditDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MasterWhatPeopleSay", x => x.MasterWhatPeopleSayId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MasterWhatPeopleSay");

            migrationBuilder.AddColumn<string>(
                name: "SystemSettingWhatPeopleSayDesc",
                table: "SystemSetting",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SystemSettingWhatPeopleSayImageUrl",
                table: "SystemSetting",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
