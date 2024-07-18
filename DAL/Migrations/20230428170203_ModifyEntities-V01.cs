using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class ModifyEntitiesV01 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "UK_TransactionCashType",
                schema: "Basic",
                table: "TransactionCashType");

            migrationBuilder.CreateIndex(
                name: "IX_TransactionCashType_CashTypeID",
                schema: "Basic",
                table: "TransactionCashType",
                column: "CashTypeID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_TransactionCashType_CashTypeID",
                schema: "Basic",
                table: "TransactionCashType");

            migrationBuilder.CreateIndex(
                name: "UK_TransactionCashType",
                schema: "Basic",
                table: "TransactionCashType",
                columns: new[] { "CashTypeID", "TransactionID" },
                unique: true);
        }
    }
}
