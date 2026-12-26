using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CompanyEmployees.Migrations;

/// <inheritdoc />
public partial class _20261226183109_InitialRoleSeed : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.InsertData(
            table: "AspNetRoles",
            columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
            values: new object[,]
            {
                { "5b0e4c1f-3d6a-4e0b-9f57-0a7c2d9e4b61", "d2a6f0b8-7c35-4b1e-8a94-6e1f3c5d7a20", "Viewer", "VIEWER" },
                { "c81f7a35-92be-4d48-b6a3-1e5d8f0c7b92", "0f9d3e7a-5b14-4c86-a2d0-8b6e4f1c9d53", "Administrator", "ADMINISTRATOR" }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DeleteData(
            table: "AspNetRoles",
            keyColumn: "Id",
            keyValue: "5b0e4c1f-3d6a-4e0b-9f57-0a7c2d9e4b61");

        migrationBuilder.DeleteData(
            table: "AspNetRoles",
            keyColumn: "Id",
            keyValue: "c81f7a35-92be-4d48-b6a3-1e5d8f0c7b92");
    }
}
