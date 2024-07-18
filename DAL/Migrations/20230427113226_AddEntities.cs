using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Security");

            migrationBuilder.EnsureSchema(
                name: "Basic");

            migrationBuilder.EnsureSchema(
                name: "Baisc");

            migrationBuilder.CreateTable(
                name: "Action",
                schema: "Security",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Action", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "CashType",
                schema: "Baisc",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CashTypeName = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CashTypeValue = table.Column<decimal>(type: "Money", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CashType", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Device",
                schema: "Basic",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MealName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MealCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    MealCount = table.Column<byte>(type: "tinyint", nullable: false),
                    MealPrice = table.Column<decimal>(type: "Money", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Device", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Resource",
                schema: "Security",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Resource", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "TransactionType",
                schema: "Basic",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransactionType", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "User",
                schema: "Security",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "CashRegister",
                schema: "Basic",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false),
                    Count = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CashRegister", x => x.ID);
                    table.ForeignKey(
                        name: "FK_CashRegister_CashType_ID",
                        column: x => x.ID,
                        principalSchema: "Baisc",
                        principalTable: "CashType",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ActionResource",
                schema: "Security",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ActionID = table.Column<long>(type: "bigint", nullable: false),
                    ResourceID = table.Column<long>(type: "bigint", nullable: false),
                    ActionResourceFullName = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActionResource", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ActionResource_Action",
                        column: x => x.ActionID,
                        principalSchema: "Security",
                        principalTable: "Action",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ActionResource_Resource",
                        column: x => x.ResourceID,
                        principalSchema: "Security",
                        principalTable: "Resource",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Transaction",
                schema: "Basic",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CreateDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    JalaliCreateDateTime = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    UserID = table.Column<long>(type: "bigint", nullable: false),
                    TransactionTypeID = table.Column<long>(type: "bigint", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transaction", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Transaction_TransactionType",
                        column: x => x.TransactionTypeID,
                        principalSchema: "Basic",
                        principalTable: "TransactionType",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Transaction_User",
                        column: x => x.UserID,
                        principalSchema: "Security",
                        principalTable: "User",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Permission",
                schema: "Security",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<long>(type: "bigint", nullable: false),
                    ActionResourceID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permission", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Action_Permission",
                        column: x => x.ActionResourceID,
                        principalSchema: "Security",
                        principalTable: "ActionResource",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_User_Permission",
                        column: x => x.UserID,
                        principalSchema: "Security",
                        principalTable: "User",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TransactionCashType",
                schema: "Basic",
                columns: table => new
                {
                    ID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CashTypeID = table.Column<long>(type: "bigint", nullable: false),
                    TransactionID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransactionCashType", x => x.ID);
                    table.ForeignKey(
                        name: "FK_TransactionCashType_CashType",
                        column: x => x.CashTypeID,
                        principalSchema: "Baisc",
                        principalTable: "CashType",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TransactionCashType_Transaction",
                        column: x => x.TransactionID,
                        principalSchema: "Basic",
                        principalTable: "Transaction",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                schema: "Baisc",
                table: "CashType",
                columns: new[] { "ID", "CashTypeName", "CashTypeValue" },
                values: new object[,]
                {
                    { 1L, "Hezar", 1000m },
                    { 2L, "DoHezar", 2000m },
                    { 3L, "PanjHezar", 5000m },
                    { 4L, "DahHezar", 10000m },
                    { 5L, "PanjahHezar", 50000m },
                    { 6L, "SadHezar", 100000m }
                });

            migrationBuilder.InsertData(
                schema: "Basic",
                table: "TransactionType",
                columns: new[] { "ID", "Title" },
                values: new object[,]
                {
                    { 1L, "Income" },
                    { 2L, "Spend" }
                });

            migrationBuilder.CreateIndex(
                name: "UK_Action_Title",
                schema: "Security",
                table: "Action",
                column: "Title",
                unique: true,
                filter: "[Title] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ActionResource_ResourceID",
                schema: "Security",
                table: "ActionResource",
                column: "ResourceID");

            migrationBuilder.CreateIndex(
                name: "UK_ActionResource",
                schema: "Security",
                table: "ActionResource",
                columns: new[] { "ActionID", "ResourceID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UK_CashType_CashTypeName",
                schema: "Baisc",
                table: "CashType",
                column: "CashTypeName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UK_CashType_CashTypeValue",
                schema: "Baisc",
                table: "CashType",
                column: "CashTypeValue",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UK_Device_MealCode",
                schema: "Basic",
                table: "Device",
                column: "MealCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UK_Device_MealName",
                schema: "Basic",
                table: "Device",
                column: "MealName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Permission_ActionResourceID",
                schema: "Security",
                table: "Permission",
                column: "ActionResourceID");

            migrationBuilder.CreateIndex(
                name: "UK_Permission",
                schema: "Security",
                table: "Permission",
                columns: new[] { "UserID", "ActionResourceID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UK_Resource_Title",
                schema: "Security",
                table: "Resource",
                column: "Title",
                unique: true,
                filter: "[Title] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Transaction_TransactionTypeID",
                schema: "Basic",
                table: "Transaction",
                column: "TransactionTypeID");

            migrationBuilder.CreateIndex(
                name: "IX_Transaction_UserID",
                schema: "Basic",
                table: "Transaction",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_TransactionCashType_TransactionID",
                schema: "Basic",
                table: "TransactionCashType",
                column: "TransactionID");

            migrationBuilder.CreateIndex(
                name: "UK_TransactionCashType",
                schema: "Basic",
                table: "TransactionCashType",
                columns: new[] { "CashTypeID", "TransactionID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UK_TransactionType_Title",
                schema: "Basic",
                table: "TransactionType",
                column: "Title",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UK_User_UserName",
                schema: "Security",
                table: "User",
                column: "UserName",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CashRegister",
                schema: "Basic");

            migrationBuilder.DropTable(
                name: "Device",
                schema: "Basic");

            migrationBuilder.DropTable(
                name: "Permission",
                schema: "Security");

            migrationBuilder.DropTable(
                name: "TransactionCashType",
                schema: "Basic");

            migrationBuilder.DropTable(
                name: "ActionResource",
                schema: "Security");

            migrationBuilder.DropTable(
                name: "CashType",
                schema: "Baisc");

            migrationBuilder.DropTable(
                name: "Transaction",
                schema: "Basic");

            migrationBuilder.DropTable(
                name: "Action",
                schema: "Security");

            migrationBuilder.DropTable(
                name: "Resource",
                schema: "Security");

            migrationBuilder.DropTable(
                name: "TransactionType",
                schema: "Basic");

            migrationBuilder.DropTable(
                name: "User",
                schema: "Security");
        }
    }
}
