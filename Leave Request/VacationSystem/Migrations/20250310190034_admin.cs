using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VacationSystem.Migrations
{
    /// <inheritdoc />
    public partial class admin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[] { "bee91d74-381f-40e4-8a7b-52f0b24dc44f", null, "Admin", "ADMIN" });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "AvailabelDays", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "bc4a6925-f34c-4ff2-ba40-dd269460bb4a", 0, 14, "39cf1066-eb8d-4d1c-a9af-c6f8a1c94474", "admin@gmail.com", false, true, null, "ADMIN@GMAIL.COM", "ADMIN@GMAIL.COM", "AQAAAAIAAYagAAAAEOjIbMgeoA5MtvtB3JtSEoznFvaVpaM3HHwyzXjN1snc6SK805WXDynLEwK/HwWaxQ==", null, false, "87410262-a1ce-4ca6-a36a-e41b5fa6cca6", false, "admin@gmail.com" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "bee91d74-381f-40e4-8a7b-52f0b24dc44f", "bc4a6925-f34c-4ff2-ba40-dd269460bb4a" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "bee91d74-381f-40e4-8a7b-52f0b24dc44f", "bc4a6925-f34c-4ff2-ba40-dd269460bb4a" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "bee91d74-381f-40e4-8a7b-52f0b24dc44f");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "bc4a6925-f34c-4ff2-ba40-dd269460bb4a");
        }
    }
}
