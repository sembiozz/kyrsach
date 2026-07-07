using Microsoft.EntityFrameworkCore;
using GateService.Models;

namespace GateService.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Payment> Payments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();

            modelBuilder.Entity<Service>().HasData(
                new Service { Id = 1, Name = "Установка автоматических ворот", Description = "Профессиональная установка автоматических ворот любой сложности. Включает монтаж, настройку и тестирование системы.", Price = 1200.00m, ImageUrl = "" },
                new Service { Id = 2, Name = "Ремонт ворот", Description = "Диагностика и ремонт автоматических ворот всех типов. Замена вышедших из строя деталей.", Price = 350.00m, ImageUrl = "" },
                new Service { Id = 3, Name = "Обслуживание ворот", Description = "Регулярное техническое обслуживание автоматических ворот для продления срока службы.", Price = 150.00m, ImageUrl = "" },
                new Service { Id = 4, Name = "Установка приводов", Description = "Монтаж и настройка приводов для распашных, откатных и секционных ворот.", Price = 800.00m, ImageUrl = "" },
                new Service { Id = 5, Name = "Автоматика и пульты", Description = "Продажа и настройка пультов управления, фотоэлементов, сигнальных ламп.", Price = 250.00m, ImageUrl = "" },
                new Service { Id = 6, Name = "Консультация и замер", Description = "Выезд специалиста на объект для замера проема и консультации по выбору ворот.", Price = 100.00m, ImageUrl = "" }
            );

            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, FirstName = "Админ", Patronymic = "Админович", Email = "admin@gates.by", Password = "admin123", Phone = "+375291111111", Role = "Admin", CreatedAt = new DateTime(2026, 1, 1) }
            );
        }
    }
}
