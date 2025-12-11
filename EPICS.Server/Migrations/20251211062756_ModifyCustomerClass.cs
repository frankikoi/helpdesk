using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EPICS.Server.Migrations
{
    /// <inheritdoc />
    public partial class ModifyCustomerClass : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_tbl_CustomerSettings",
                table: "tbl_CustomerSettings");

            migrationBuilder.RenameTable(
                name: "tbl_CustomerSettings",
                newName: "tbl_Customers");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbl_Customers",
                table: "tbl_Customers",
                column: "CustomerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_tbl_Customers",
                table: "tbl_Customers");

            migrationBuilder.RenameTable(
                name: "tbl_Customers",
                newName: "tbl_CustomerSettings");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tbl_CustomerSettings",
                table: "tbl_CustomerSettings",
                column: "CustomerId");
        }
    }
}
