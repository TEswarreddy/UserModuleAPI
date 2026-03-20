using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace UserModuleAPI.Migrations
{
    /// <inheritdoc />
    public partial class upadatedForSecurity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FailedLoginAttempts",
                table: "Users",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "LockoutEnd",
                table: "Users",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "City",
                table: "UserProfiles",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Country",
                table: "UserProfiles",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "Roles",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateTable(
                name: "AuditLogs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Action = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    EntityName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EntityId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    IPAddress = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    UserAgent = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Timestamp = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AuditLogs_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Permissions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Permissions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RefreshTokens",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Token = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsRevoked = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RefreshTokens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RefreshTokens_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RolePermissions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoleId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PermissionId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RolePermissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RolePermissions_Permissions_PermissionId",
                        column: x => x.PermissionId,
                        principalTable: "Permissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RolePermissions_Roles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { new Guid("1ea87624-d0f2-4be9-80b6-f501a8d03a7c"), " Manage User  permission", "ManageUsers" },
                    { new Guid("38d2a903-0083-4d24-8833-685ac9ff028b"), "cancel Booking  permission", "CancelBooking" },
                    { new Guid("63d0d8fa-3b84-4427-982f-fbbbc96a6747"), "Update Flight permission", "UpdateFlight" },
                    { new Guid("b9ab6655-d9ff-4b5f-baba-130aaea4efc3"), "View Report permission", "ViewReports" },
                    { new Guid("c620d564-bcbf-408e-b59a-25e3e15f5b25"), "CreateFlight permission", "CreateFlight" },
                    { new Guid("d0843282-14eb-4ea8-9360-9259815dd261"), "Delete Flight permission", "DeleteFlight" },
                    { new Guid("f5b13cb7-4529-48fe-837d-a95be9722aed"), "Update Price permission", "UpdatePricing" }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "CreatedAt", "Description", "Name" },
                values: new object[,]
                {
                    { new Guid("70bd6a30-5275-4a78-9b5f-097822ea1489"), new DateTime(2026, 2, 19, 12, 32, 19, 504, DateTimeKind.Utc).AddTicks(6919), "Airline staff", "Staff" },
                    { new Guid("72880a5b-b88f-4955-b072-2c809c49b153"), new DateTime(2026, 2, 19, 12, 32, 19, 504, DateTimeKind.Utc).AddTicks(6921), "Manages dynamic pricing", "PricingManager" },
                    { new Guid("72b0607a-b8f2-4a8f-872f-33fa0b7e8b49"), new DateTime(2026, 2, 19, 12, 32, 19, 504, DateTimeKind.Utc).AddTicks(6912), "Regular passenger role", "Passenger" },
                    { new Guid("ea5c7bce-1469-4029-931b-2ab5229094ec"), new DateTime(2026, 2, 19, 12, 32, 19, 504, DateTimeKind.Utc).AddTicks(6917), "System administrator", "Admin" }
                });

            migrationBuilder.InsertData(
                table: "RolePermissions",
                columns: new[] { "Id", "PermissionId", "RoleId" },
                values: new object[,]
                {
                    { new Guid("4a0eb7ab-f5cd-4c7f-a2a8-30e40a232c51"), new Guid("38d2a903-0083-4d24-8833-685ac9ff028b"), new Guid("72b0607a-b8f2-4a8f-872f-33fa0b7e8b49") },
                    { new Guid("5cea5ff5-2ec7-4c85-b94a-4f8da485a980"), new Guid("38d2a903-0083-4d24-8833-685ac9ff028b"), new Guid("70bd6a30-5275-4a78-9b5f-097822ea1489") },
                    { new Guid("5d8e06f1-9457-42b1-8271-834a3817674a"), new Guid("63d0d8fa-3b84-4427-982f-fbbbc96a6747"), new Guid("ea5c7bce-1469-4029-931b-2ab5229094ec") },
                    { new Guid("698285b4-89e7-42ca-9299-202c60a4f194"), new Guid("c620d564-bcbf-408e-b59a-25e3e15f5b25"), new Guid("ea5c7bce-1469-4029-931b-2ab5229094ec") },
                    { new Guid("79062eca-f2f9-41e2-af6f-7e1f2d81cb06"), new Guid("d0843282-14eb-4ea8-9360-9259815dd261"), new Guid("ea5c7bce-1469-4029-931b-2ab5229094ec") },
                    { new Guid("8a337053-6099-4370-946e-e377cd72f55c"), new Guid("f5b13cb7-4529-48fe-837d-a95be9722aed"), new Guid("72880a5b-b88f-4955-b072-2c809c49b153") },
                    { new Guid("a0a85704-c463-4044-803b-c930d2f04981"), new Guid("38d2a903-0083-4d24-8833-685ac9ff028b"), new Guid("ea5c7bce-1469-4029-931b-2ab5229094ec") },
                    { new Guid("bdf63847-6a6f-4eb2-a924-bac483cd6d97"), new Guid("b9ab6655-d9ff-4b5f-baba-130aaea4efc3"), new Guid("ea5c7bce-1469-4029-931b-2ab5229094ec") },
                    { new Guid("e17ef7b0-28b2-466b-a873-5d1fbd20dfed"), new Guid("f5b13cb7-4529-48fe-837d-a95be9722aed"), new Guid("ea5c7bce-1469-4029-931b-2ab5229094ec") },
                    { new Guid("f3633e67-b0e5-449a-8586-4f1d1064419b"), new Guid("1ea87624-d0f2-4be9-80b6-f501a8d03a7c"), new Guid("ea5c7bce-1469-4029-931b-2ab5229094ec") }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_UserId",
                table: "AuditLogs",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_RefreshTokens_UserId",
                table: "RefreshTokens",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissions_PermissionId",
                table: "RolePermissions",
                column: "PermissionId");

            migrationBuilder.CreateIndex(
                name: "IX_RolePermissions_RoleId",
                table: "RolePermissions",
                column: "RoleId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AuditLogs");

            migrationBuilder.DropTable(
                name: "RefreshTokens");

            migrationBuilder.DropTable(
                name: "RolePermissions");

            migrationBuilder.DropTable(
                name: "Permissions");

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("70bd6a30-5275-4a78-9b5f-097822ea1489"));

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("72880a5b-b88f-4955-b072-2c809c49b153"));

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("72b0607a-b8f2-4a8f-872f-33fa0b7e8b49"));

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("ea5c7bce-1469-4029-931b-2ab5229094ec"));

            migrationBuilder.DropColumn(
                name: "FailedLoginAttempts",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "LockoutEnd",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "City",
                table: "UserProfiles");

            migrationBuilder.DropColumn(
                name: "Country",
                table: "UserProfiles");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "Roles");
        }
    }
}
