using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EPICS.Server.Migrations
{
    /// <inheritdoc />
    public partial class Update_Currency_table : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "tbl_Currency",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "CreatedBy",
                table: "tbl_Currency",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "tbl_Currency",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "LastModifiedBy",
                table: "tbl_Currency",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RowVersion",
                table: "tbl_Currency",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "tbl_Currency");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "tbl_Currency");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "tbl_Currency");

            migrationBuilder.DropColumn(
                name: "LastModifiedBy",
                table: "tbl_Currency");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "tbl_Currency");
        }
    }
}
