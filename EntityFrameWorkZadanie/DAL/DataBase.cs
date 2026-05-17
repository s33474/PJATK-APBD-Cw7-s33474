using System.ComponentModel;
using EntityFrameWorkZadanie.Entities;

using Microsoft.EntityFrameworkCore;

namespace EntityFrameWorkZadanie.DAL;


public class DataBase(DbContextOptions opt) : DbContext(opt) {
    
    public DbSet<PCs> PCs { get; set; }
    public DbSet<PCComponents> PCComponents { get; set; }
    public DbSet<Components> Components { get; set; }
    public DbSet<ComponentTypes> ComponentTypes { get; set; }
    public DbSet<ComponentManufacturers> ComponentManufacturers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<PCComponents>()
            .HasKey(pc => new { pc.PCId, pc.ComponentCode });
        
        modelBuilder.Entity<PCComponents>().HasOne(pc => pc.PCs)
            .WithMany(p => p.PCComponents)
            .HasForeignKey(pc => pc.PCId);
        
        modelBuilder.Entity<PCComponents>().HasOne(pc => pc.Components)
            .WithMany(p => p.PCComponents)
            .HasForeignKey(pc => pc.ComponentCode);
        
        modelBuilder.Entity<ComponentManufacturers>().HasData(
            new ComponentManufacturers { Id = 1, Abbreviation = "AMD", FullName = "Advanced Micro Devices", date = new DateTime(1969, 5, 1) },
            new ComponentManufacturers { Id = 2, Abbreviation = "INTEL", FullName = "Intel Corporation", date = new DateTime(1968, 7, 18) },
            new ComponentManufacturers { Id = 3, Abbreviation = "ASUS", FullName = "ASUSTeK Computer Inc.", date = new DateTime(1989, 4, 2) }
        );
        modelBuilder.Entity<ComponentTypes>().HasData(
            new ComponentTypes { Id = 1, Abbreviation = "CPU", Name = "Procesor" },
            new ComponentTypes { Id = 2, Abbreviation = "GPU", Name = "Karta Graficzna" },
            new ComponentTypes { Id = 3, Abbreviation = "MOBO", Name = "Płyta Główna" }
        );
        modelBuilder.Entity<PCs>().HasData(
            new PCs { Id = 1, Name = "Gamer Pro X", Weight = 12.5f, Warranty = 24, CreatedAt = new DateTime(2023, 10, 1), Stock = 10 },
            new PCs { Id = 2, Name = "Office Basic", Weight = 5.2f, Warranty = 12, CreatedAt = new DateTime(2023, 10, 5), Stock = 50 },
            new PCs { Id = 3, Name = "Home Media", Weight = 8.0f, Warranty = 36, CreatedAt = new DateTime(2023, 11, 10), Stock = 20 }
        );
        modelBuilder.Entity<Components>().HasData(
            new Components { Code = "COMP000001", Name = "Ryzen 5 5600X", Description = "Wydajny procesor 6-rdzeniowy", ComponentManuFacturersId = 1, ComponentTypesId = 1 },
            new Components { Code = "COMP000002", Name = "Core i5-12400F", Description = "Procesor biurowy/gamingowy", ComponentManuFacturersId = 2, ComponentTypesId = 1 },
            new Components { Code = "COMP000003", Name = "ROG STRIX B550-F", Description = "Płyta główna AM4 dla graczy", ComponentManuFacturersId = 3, ComponentTypesId = 3 }
        );
        modelBuilder.Entity<PCComponents>().HasData(
            new PCComponents { PCId = 1, ComponentCode = "COMP000001", Amount = 1 }, 
            new PCComponents { PCId = 1, ComponentCode = "COMP000003", Amount = 1 }, 
            new PCComponents { PCId = 2, ComponentCode = "COMP000002", Amount = 1 }  
        );
    }
}
