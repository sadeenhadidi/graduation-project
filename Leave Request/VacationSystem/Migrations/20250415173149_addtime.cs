using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VacationSystem.Migrations
{
    /// <inheritdoc />
    public partial class addtime : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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

            migrationBuilder.AlterColumn<DateOnly>(
                name: "StartDate",
                table: "Requests",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "EndDate",
                table: "Requests",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.AddColumn<TimeOnly>(
                name: "EndTime",
                table: "Requests",
                type: "time",
                nullable: true);

            migrationBuilder.AddColumn<TimeOnly>(
                name: "StartTime",
                table: "Requests",
                type: "time",
                nullable: true);

            migrationBuilder.AlterColumn<double>(
                name: "AvailabelDays",
                table: "AspNetUsers",
                type: "float",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[] { "1ecd77cf-4d51-488c-89fc-497e277d76e3", null, "Admin", "ADMIN" });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "AvailabelDays", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "0daa0da9-25d5-476e-b469-e20182c8bb98", 0, 14.0, "197c42b3-6968-46cd-ba91-148d33c432b8", "admin@gmail.com", false, true, null, "ADMIN@GMAIL.COM", "ADMIN@GMAIL.COM", "AQAAAAIAAYagAAAAED41QYaqpK+CXLBv290biO/6U2BXl7OvjTaiKZwUZZmVjqjEYZTp1OBGXXQNsFzLLw==", null, false, "38f39e2a-d981-497b-8ce5-354606b449de", false, "admin@gmail.com" });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "1ecd77cf-4d51-488c-89fc-497e277d76e3", "0daa0da9-25d5-476e-b469-e20182c8bb98" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "1ecd77cf-4d51-488c-89fc-497e277d76e3", "0daa0da9-25d5-476e-b469-e20182c8bb98" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "1ecd77cf-4d51-488c-89fc-497e277d76e3");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "0daa0da9-25d5-476e-b469-e20182c8bb98");

            migrationBuilder.DropColumn(
                name: "EndTime",
                table: "Requests");

            migrationBuilder.DropColumn(
                name: "StartTime",
                table: "Requests");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "StartDate",
                table: "Requests",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1),
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateOnly>(
                name: "EndDate",
                table: "Requests",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1),
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "AvailabelDays",
                table: "AspNetUsers",
                type: "int",
                nullable: false,
                oldClrType: typeof(double),
                oldType: "float");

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
    }
}
