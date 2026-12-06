using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CarRental.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CarRental.Api.Data
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions options) : base(options) {}
        public DbSet<Usuario> Usuario { get; set; }
        public DbSet<Auto> Auto { get; set; }
        public DbSet<Alquiler> Alquiler { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Auto>()
                    .Property(c => c.Precio)
                    .HasPrecision(18, 2); // 18 dígitos en total, 2 decimales



            base.OnModelCreating(modelBuilder);
        }
    }
}