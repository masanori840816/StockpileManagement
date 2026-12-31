using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace StockpileManagement.Migrations;

/// <inheritdoc />
public partial class _20261231145125_CreateUser : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterDatabase()
            .Annotation("Npgsql:PostgresExtension:citext", ",,");

        migrationBuilder.CreateTable(
            name: "application_user",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                user_name = table.Column<string>(type: "citext", nullable: false),
                email = table.Column<string>(type: "citext", nullable: false),
                password = table.Column<string>(type: "text", nullable: false),
                last_update_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_application_user", x => x.id);
            });

        migrationBuilder.InsertData(
            table: "application_user",
            columns: new[] { "id", "email", "last_update_date", "password", "user_name" },
            values: new object[] { -1L, "admin@example.com", new DateTime(2024, 6, 6, 0, 0, 0, 0, DateTimeKind.Utc), "AQAAAAIAAYagAAAAEDE21OGBBVO54eeSK012A4kIZzaTR2nlhLqWSsmJGpuIl7GED+SHbQ7V3A98gCL3Ug==", "admin_example" });

        migrationBuilder.CreateIndex(
            name: "IX_application_user_email",
            table: "application_user",
            column: "email",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_application_user_user_name",
            table: "application_user",
            column: "user_name",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "application_user");

        migrationBuilder.AlterDatabase()
            .OldAnnotation("Npgsql:PostgresExtension:citext", ",,");
    }
}
