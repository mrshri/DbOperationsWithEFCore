using DbOperationsWithEFCore.Models;
using Microsoft.EntityFrameworkCore;

namespace DbOperationsWithEFCore.DATA
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> Options) : base(Options)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           modelBuilder.Entity<Currency>().HasData(
                new Currency { Id = 1, Title = "INR", Description = "Indian INR" },
                new Currency { Id = 2, Title = "USD", Description = "United States Dollar" },
                new Currency { Id = 3, Title = "EUR", Description = "Euro" },
                new Currency { Id = 4, Title = "GBP", Description = "British Pound" },
                new Currency { Id = 5, Title = "GBP", Description = "British Pound" }
            );
            modelBuilder.Entity<Language>().HasData(
                new Language { Id = 1, Title = "English", Description = "English Language" },
                new Language { Id = 2, Title = "Spanish", Description = "Spanish Language" },
                new Language { Id = 3, Title = "French", Description = "French Language" },
                new Language { Id = 4, Title = "German", Description = "German Language" }
            );
        }

        public DbSet<Book> Books { get; set; }
        public DbSet<Language> Languages { get; set; }
        public DbSet<BookPrice> BookPrices { get; set; }
        public DbSet<Currency> Currencies { get; set; }
        public DbSet<Author> Authors { get; set; }

    }
}
