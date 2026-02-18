using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Restaurant.Migrations
{
    /// <inheritdoc />
    public partial class neddb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MasterCategoryMenu_MasterMenu_MasterMenuId",
                table: "MasterCategoryMenu");

            migrationBuilder.DropIndex(
                name: "IX_MasterCategoryMenu_MasterMenuId",
                table: "MasterCategoryMenu");

            migrationBuilder.DropColumn(
                name: "UserName",
                table: "MaterRegisterModel");

            migrationBuilder.DropColumn(
                name: "MasterMenuId",
                table: "MasterCategoryMenu");

            migrationBuilder.RenameColumn(
                name: "Email",
                table: "MasterLoginModel",
                newName: "UserName");

            migrationBuilder.AlterColumn<string>(
                name: "MasterItemMenuImageUrl",
                table: "MasterItemMenu",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UserName",
                table: "MasterLoginModel",
                newName: "Email");

            migrationBuilder.AddColumn<string>(
                name: "UserName",
                table: "MaterRegisterModel",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "MasterItemMenuImageUrl",
                table: "MasterItemMenu",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MasterMenuId",
                table: "MasterCategoryMenu",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_MasterCategoryMenu_MasterMenuId",
                table: "MasterCategoryMenu",
                column: "MasterMenuId");

            migrationBuilder.AddForeignKey(
                name: "FK_MasterCategoryMenu_MasterMenu_MasterMenuId",
                table: "MasterCategoryMenu",
                column: "MasterMenuId",
                principalTable: "MasterMenu",
                principalColumn: "MasterMenuId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
