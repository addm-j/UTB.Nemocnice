using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UTB.Nemocnice.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class mysql_130_medical_record_attachment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AttachmentFileName",
                table: "MedicalRecord",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "AttachmentPath",
                table: "MedicalRecord",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEIEN8a3ULzPGkznmWILG7J854mdof9KOJ6bF9gK97fKy1mkGEwH+EVJtB3cOG1KC2g==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAENVloC8vesDPaquqkdogEF4dQFC3MvrYVlsGzAmuUcBW3rEEhO9Fl3+dSdwqqT+4tQ==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 3,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEOqJx8yBPwQVEdKraDJzDAfkBMw9tgA8YYVheDDsXn1O1uKfokwCXv3CaSp9MKyXdg==");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AttachmentFileName",
                table: "MedicalRecord");

            migrationBuilder.DropColumn(
                name: "AttachmentPath",
                table: "MedicalRecord");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 1,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEBcWLnpRivFVGB2nLuJ8qZM1eod0etWgtqcZyr9nURpHxWYMZs7IC0dsmYEw4o+JQQ==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 2,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEOX+uFh/SxHKp/w3jQpvufIqrHqUiYdfi1hF5gn0FJnpqA0IkM2rUEFDoeQsLgxrrw==");

            migrationBuilder.UpdateData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: 3,
                column: "PasswordHash",
                value: "AQAAAAIAAYagAAAAEPSvmx2Qc5OQgMl3uXYwu63nJSD/6ldNaw0Q4Z33k6BByUUpMhpRHewNdeiAfAM3sA==");
        }
    }
}
