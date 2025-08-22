using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VacationSystem.Migrations
{
    /// <inheritdoc />
    public partial class @null : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "19a04218-a706-4327-ab69-fa7755c29079", "9d7d96ce-d82c-4a81-baba-986c9165b3fc" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "19a04218-a706-4327-ab69-fa7755c29079");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "9d7d96ce-d82c-4a81-baba-986c9165b3fc");

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "Announcements",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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

            migrationBuilder.AlterColumn<string>(
                name: "UserId",
                table: "Announcements",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[] { "19a04218-a706-4327-ab69-fa7755c29079", null, "Admin", "ADMIN" });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "AvailabelDays", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "9d7d96ce-d82c-4a81-baba-986c9165b3fc", 0, 14.0, "440034f0-d0b6-4128-9172-b7c5ab1c5f1c", "admin@gmail.com", false, true, null, "ADMIN@GMAIL.COM", "ADMIN@GMAIL.COM", "AQAAAAIAAYagAAAAEESEhk04VraMipMhZtH99g18lel6+Z/VZHEyxD/B0DpKd/KD6dCdQm24PaErHvID7w==", null, false, "a09d59da-5b02-4d2e-8fee-72efb891c0fc", false, "admin@gmail.com" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "19a04218-a706-4327-ab69-fa7755c29079", "9d7d96ce-d82c-4a81-baba-986c9165b3fc" });
        }
    }
}
