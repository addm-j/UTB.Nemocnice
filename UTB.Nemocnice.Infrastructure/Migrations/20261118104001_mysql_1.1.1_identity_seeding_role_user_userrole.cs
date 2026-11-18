using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace UTB.Nemocnice.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class mysql_111_identity_seeding_role_user_userrole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { 1, "1", "Admin", "ADMIN" },
                    { 2, "2", "Doctor", "DOCTOR" },
                    { 3, "3", "Nurse", "NURSE" },
                    { 4, "4", "Patient", "PATIENT" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "FirstName", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { 1, 0, "admin_concurrency_stamp", "admin@nemocnice.cz", true, "Hlavní", "Administrátor", false, null, "ADMIN@NEMOCNICE.CZ", "ADMIN", "AQAAAAIAAYagAAAAEEcXhMuiycjmVAx/PQjmEEBbshM7InOSGHRJVK6LeY1vU8zRQ+UfRxonWXQeU1qQBg==", null, false, "admin_security_stamp", false, "admin" },
                    { 2, 0, "doctor_concurrency_stamp", "novak@nemocnice.cz", true, "Jan", "Novák", false, null, "NOVAK@NEMOCNICE.CZ", "DOCTOR", "AQAAAAIAAYagAAAAEB4DDhz0sA+uo9V3WMA/BBq6FvPGiFrkOBCguS2IwqdiMaa4N2noBEiorXssc+eJ5A==", null, false, "doctor_security_stamp", false, "doctor" },
                    { 3, 0, "patient_concurrency_stamp", "karel@seznam.cz", true, "Karel", "Vomáčka", false, null, "KAREL@SEZNAM.CZ", "PATIENT", "AQAAAAIAAYagAAAAEB0eViLiG8E1sC0UVSFm0m9C2xkUMPJBFMNmyueeci+fO3isFTVKC1sCBso5zRZVsg==", null, false, "patient_security_stamp", false, "patient" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[,]
                {
                    { 1, 1 },
                    { 2, 2 },
                    { 4, 3 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { 2, 2 });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { 4, 3 });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
