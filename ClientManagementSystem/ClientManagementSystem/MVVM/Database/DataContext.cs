using ClientManagementSystem.MVVM.Class;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace YourApp.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Client> People { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Update with your database connection string
            optionsBuilder.UseSqlServer(
                "Server=YOUR_SERVER_NAME;Database=YOUR_DATABASE_NAME;Trusted_Connection=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Optional: configure models (e.g. table names, keys)
            modelBuilder.Entity<Client>().ToTable("People");
        }
    }
}
