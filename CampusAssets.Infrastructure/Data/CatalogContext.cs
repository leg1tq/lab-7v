using Microsoft.EntityFrameworkCore;
using CampusAssets.Domain.Model;

namespace CampusAssets.Infrastructure.Data;

public sealed class CatalogContext(DbContextOptions<CatalogContext> options) : DbContext(options)
{
    public DbSet<Classroom> Classrooms => Set<Classroom>();
    public DbSet<Resource> Resources => Set<Resource>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var classrooms = modelBuilder.Entity<Classroom>();
        classrooms.ToTable("Classrooms");
        classrooms.HasKey(item => item.Id);
        classrooms.HasIndex(item => item.Code).IsUnique();
        classrooms.Property(item => item.Code).HasMaxLength(24).IsRequired();
        classrooms.Property(item => item.Name).HasMaxLength(120).IsRequired();
        classrooms.Property(item => item.Building).HasMaxLength(80).IsRequired();
        classrooms.HasData(
            new
            {
                Id = new Guid("22222222-2222-4222-8222-222222222101"),
                Code = "A-204",
                Name = "Компьютерный класс",
                Building = "Корпус А",
                Capacity = 24
            },
            new
            {
                Id = new Guid("22222222-2222-4222-8222-222222222102"),
                Code = "B-115",
                Name = "Лекционная аудитория",
                Building = "Корпус Б",
                Capacity = 58
            },
            new
            {
                Id = new Guid("22222222-2222-4222-8222-222222222103"),
                Code = "A-310",
                Name = "Лаборатория проектирования",
                Building = "Корпус А",
                Capacity = 18
            });

        var resources = modelBuilder.Entity<Resource>();
        resources.ToTable("Resources");
        resources.HasKey(item => item.Id);
        resources.HasIndex(item => item.InventoryCode).IsUnique();
        resources.Property(item => item.InventoryCode).HasMaxLength(24).IsRequired();
        resources.Property(item => item.Name).HasMaxLength(140).IsRequired();
        resources.Property(item => item.Notes).HasMaxLength(240).IsRequired();
        resources.HasOne(item => item.Classroom).WithMany(item => item.Resources)
            .HasForeignKey(item => item.ClassroomId).OnDelete(DeleteBehavior.Restrict);
        resources.HasData(
            new
            {
                Id = new Guid("22222222-2222-4222-8222-222222222201"),
                InventoryCode = "EQ-120",
                Name = "Учебная рабочая станция",
                Category = ResourceCategory.Equipment,
                Quantity = 24,
                State = ResourceState.Available,
                LicenseUntil = (DateOnly?)null,
                Notes = "Комплект с монитором и клавиатурой.",
                ClassroomId = new Guid("22222222-2222-4222-8222-222222222101")
            },
            new
            {
                Id = new Guid("22222222-2222-4222-8222-222222222202"),
                InventoryCode = "SW-031",
                Name = "Учебный пакет САПР",
                Category = ResourceCategory.Software,
                Quantity = 18,
                State = ResourceState.Available,
                LicenseUntil = (DateOnly?)new DateOnly(2028, 8, 31),
                Notes = "Сетевые лицензии лаборатории.",
                ClassroomId = new Guid("22222222-2222-4222-8222-222222222103")
            },
            new
            {
                Id = new Guid("22222222-2222-4222-8222-222222222203"),
                InventoryCode = "FU-052",
                Name = "Стол лекционный",
                Category = ResourceCategory.Furniture,
                Quantity = 29,
                State = ResourceState.Maintenance,
                LicenseUntil = (DateOnly?)null,
                Notes = "Партия, требуется обследование креплений.",
                ClassroomId = new Guid("22222222-2222-4222-8222-222222222102")
            });
    }
}
