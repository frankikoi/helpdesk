using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EPICS.Server.Migrations
{
    /// <inheritdoc />
    public partial class addGeneralSettingTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_tbl_UserAccessible",
                table: "tbl_UserAccessible");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbl_Department",
                table: "tbl_Department");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbl_Currency",
                table: "tbl_Currency");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbl_CBDGroup",
                table: "tbl_CBDGroup");

            migrationBuilder.RenameTable(
                name: "tbl_UserAccessible",
                newName: "tbl_UserAccessibles");

            migrationBuilder.RenameTable(
                name: "tbl_Department",
                newName: "tbl_Departments");

            migrationBuilder.RenameTable(
                name: "tbl_Currency",
                newName: "tbl_Currencys");

            migrationBuilder.RenameTable(
                name: "tbl_CBDGroup",
                newName: "tbl_CBDGroups");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbl_UserAccessibles",
                table: "tbl_UserAccessibles",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbl_Departments",
                table: "tbl_Departments",
                column: "DepartmentId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbl_Currencys",
                table: "tbl_Currencys",
                column: "CurrencyId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbl_CBDGroups",
                table: "tbl_CBDGroups",
                column: "CBDGroupId");

            migrationBuilder.CreateTable(
                name: "tbl_GeneralSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LockOutLimit = table.Column<int>(type: "int", nullable: false),
                    PasswordDuration = table.Column<int>(type: "int", nullable: false),
                    ItemsPerPageView = table.Column<int>(type: "int", nullable: false),
                    PasswordMinLength = table.Column<int>(type: "int", nullable: false),
                    PasswordMaxLength = table.Column<int>(type: "int", nullable: false),
                    PassKeyReset = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RowVersion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedBy = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_GeneralSettings", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tbl_GeneralSettings");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbl_UserAccessibles",
                table: "tbl_UserAccessibles");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbl_Departments",
                table: "tbl_Departments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbl_Currencys",
                table: "tbl_Currencys");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tbl_CBDGroups",
                table: "tbl_CBDGroups");

            migrationBuilder.RenameTable(
                name: "tbl_UserAccessibles",
                newName: "tbl_UserAccessible");

            migrationBuilder.RenameTable(
                name: "tbl_Departments",
                newName: "tbl_Department");

            migrationBuilder.RenameTable(
                name: "tbl_Currencys",
                newName: "tbl_Currency");

            migrationBuilder.RenameTable(
                name: "tbl_CBDGroups",
                newName: "tbl_CBDGroup");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbl_UserAccessible",
                table: "tbl_UserAccessible",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbl_Department",
                table: "tbl_Department",
                column: "DepartmentId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbl_Currency",
                table: "tbl_Currency",
                column: "CurrencyId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbl_CBDGroup",
                table: "tbl_CBDGroup",
                column: "CBDGroupId");
        }
    }
}
