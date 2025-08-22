using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VacationSystem.Migrations
{
    /// <inheritdoc />
    public partial class otherreason : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "77ac2359-37bf-4f8e-bb15-1dd3f28e41a2", "cc9021d6-aa65-4c90-9020-9c291b4bcb74" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "77ac2359-37bf-4f8e-bb15-1dd3f28e41a2");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "cc9021d6-aa65-4c90-9020-9c291b4bcb74");

            migrationBuilder.AddColumn<string>(
                name: "OtherReason",
                table: "Requests",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[] { "ddd2c030-b711-4819-8ce6-5a478b27e461", null, "Admin", "ADMIN" });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "AvailabelDays", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "9dc1a5d1-0ee5-4fee-8274-0e72ae6446ee", 0, 14.0, "9d890a28-5a56-4562-be53-56370aea3c2c", "admin@gmail.com", false, true, null, "ADMIN@GMAIL.COM", "ADMIN@GMAIL.COM", "AQAAAAIAAYagAAAAEKfG+Q7gFc/AjdeGVKS/bv5RvaDFEQeuar2ZWj1fhbtB9SaBVfrK8P+Yh3SHvqpDvw==", null, false, "a0abc173-2c13-44ac-a6bc-d372d9362eea", false, "admin@gmail.com" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "ddd2c030-b711-4819-8ce6-5a478b27e461", "9dc1a5d1-0ee5-4fee-8274-0e72ae6446ee" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "ddd2c030-b711-4819-8ce6-5a478b27e461", "9dc1a5d1-0ee5-4fee-8274-0e72ae6446ee" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "ddd2c030-b711-4819-8ce6-5a478b27e461");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "9dc1a5d1-0ee5-4fee-8274-0e72ae6446ee");

            migrationBuilder.DropColumn(
                name: "OtherReason",
                table: "Requests");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[] { "77ac2359-37bf-4f8e-bb15-1dd3f28e41a2", null, "Admin", "ADMIN" });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "AvailabelDays", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "cc9021d6-aa65-4c90-9020-9c291b4bcb74", 0, 14.0, "12544254-9396-4cba-be00-b06e050718e3", "admin@gmail.com", false, true, null, "ADMIN@GMAIL.COM", "ADMIN@GMAIL.COM", "AQAAAAIAAYagAAAAEDCprZBTX+kHbVYmu3YXPTowZfyY6borjc3DQAZL0b+JQc0S4tQzPE277t21znk+pw==", null, false, "47fbde80-6ae9-49c1-9059-dd7f545cffbc", false, "admin@gmail.com" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "77ac2359-37bf-4f8e-bb15-1dd3f28e41a2", "cc9021d6-aa65-4c90-9020-9c291b4bcb74" });
        }
    }
}
