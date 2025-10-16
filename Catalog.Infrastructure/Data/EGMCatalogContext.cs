using Catalog.Entities;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Infrastructure.Data
{
    public class EGMCatalogContext : DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }


        public EGMCatalogContext(DbContextOptions<EGMCatalogContext> options) : base(options)
        {

        }

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=EGMSampleDB;" +
        //        "Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;" +
        //        "Application Intent=ReadWrite;Multi Subnet Failover=False");
        //}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>().Property(p => p.Name).IsRequired().HasMaxLength(250);
            modelBuilder.Entity<Product>().HasOne(p => p.Category).WithMany(c => c.Products)
                                                                .HasForeignKey(p => p.CategoryId)
                                                                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Category>().HasData(new Category { Id = 1, Name = "Elektronik" },
                                                    new Category { Id = 2, Name = "Kırtasiye" }
            );

            var sampleDate = new DateTime(2025, 10, 15);

            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Dell", CategoryId = 1, Description = "Dell xps 15", CratedDate = sampleDate, Price = 10, Raiting = 4.6, StockCount = 100 },
                new Product { Id = 2, Name = "A4Defter", CategoryId = 2, Description = "Harita Metod", CratedDate = sampleDate, Price = 15, Raiting = 1.1, StockCount = 50 }
            );

        }

    }
}
