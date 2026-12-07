using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using CampusAssets.Infrastructure.Data;

namespace CampusAssets.Infrastructure.Migrations;

[DbContext(typeof(CatalogContext))]
[Migration("20261206000100_InitialCatalog")]
public sealed class InitialCatalog : Migration
{
    protected override void Up(MigrationBuilder migration)
    {
        migration.CreateTable(
            name: "Classrooms",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                Code = table.Column<string>(type: "TEXT", maxLength: 24, nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 120, nullable: false),
                Building = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false),
                Capacity = table.Column<int>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Classrooms", item => item.Id);
            });
        migration.CreateIndex("IX_Classrooms_Code", "Classrooms", "Code", unique: true);

        migration.InsertData(
            table: "Classrooms",
            columns: ["Id", "Code", "Name", "Building", "Capacity"],
            columnTypes: ["TEXT", "TEXT", "TEXT", "TEXT", "INTEGER"],
            values: new object?[,]
            {
                { new Guid("22222222-2222-4222-8222-222222222101"), "A-204", "Компьютерный класс", "Корпус А", 24 },
                { new Guid("22222222-2222-4222-8222-222222222102"), "B-115", "Лекционная аудитория", "Корпус Б", 58 },
                { new Guid("22222222-2222-4222-8222-222222222103"), "A-310", "Лаборатория проектирования", "Корпус А", 18 }
            });

        migration.CreateTable(
            name: "Resources",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                InventoryCode = table.Column<string>(type: "TEXT", maxLength: 24, nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 140, nullable: false),
                Category = table.Column<int>(type: "INTEGER", nullable: false),
                Quantity = table.Column<int>(type: "INTEGER", nullable: false),
                State = table.Column<int>(type: "INTEGER", nullable: false),
                LicenseUntil = table.Column<DateOnly>(type: "TEXT", nullable: true),
                Notes = table.Column<string>(type: "TEXT", maxLength: 240, nullable: false),
                ClassroomId = table.Column<Guid>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Resources", item => item.Id);
                table.ForeignKey("FK_Resources_Classrooms_ClassroomId", item => item.ClassroomId,
                    "Classrooms", "Id", onDelete: ReferentialAction.Restrict);
            });
        migration.CreateIndex("IX_Resources_InventoryCode", "Resources", "InventoryCode", unique: true);
        migration.CreateIndex("IX_Resources_ClassroomId", "Resources", "ClassroomId");

        migration.InsertData(
            table: "Resources",
            columns: ["Id", "InventoryCode", "Name", "Category", "Quantity", "State", "LicenseUntil", "Notes", "ClassroomId"],
            columnTypes: ["TEXT", "TEXT", "TEXT", "INTEGER", "INTEGER", "INTEGER", "TEXT", "TEXT", "TEXT"],
            values: new object?[,]
            {
                { new Guid("22222222-2222-4222-8222-222222222201"), "EQ-120", "Учебная рабочая станция", 1, 24, 1, null, "Комплект с монитором и клавиатурой.", new Guid("22222222-2222-4222-8222-222222222101") },
                { new Guid("22222222-2222-4222-8222-222222222202"), "SW-031", "Учебный пакет САПР", 2, 18, 1, "2028-08-31", "Сетевые лицензии лаборатории.", new Guid("22222222-2222-4222-8222-222222222103") },
                { new Guid("22222222-2222-4222-8222-222222222203"), "FU-052", "Стол лекционный", 3, 29, 2, null, "Партия, требуется обследование креплений.", new Guid("22222222-2222-4222-8222-222222222102") }
            });
    }

    protected override void Down(MigrationBuilder migration)
    {
        migration.DropTable("Resources");
        migration.DropTable("Classrooms");
    }
}
