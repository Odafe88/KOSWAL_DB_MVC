using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CITTADB_MVC.Models;
using Microsoft.EntityFrameworkCore;

namespace CITTADB_MVC.Data
{
    public class DashboardDbContext : DbContext
    {
        public DashboardDbContext(DbContextOptions<DashboardDbContext> options) : base(options)
        {

        }
        public DbSet<Company> Companies { get; set; }
        public DbSet<Module> Modules { get; set; }
        public DbSet<CompanyModule> CompanyModules { get; set; }
        public DbSet<Kpi> Kpis { get; set; }
        public DbSet<CreatorPasscode> CreatorPasscodes { get; set; }
        public DbSet<Chart> Charts { get; set; }
        public DbSet<DashboardData> DashboardData { get; set; }
        public DbSet<PasscodeResetToken> PasscodeResetTokens { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Company>()
                .HasIndex(c => new { c.CompanyCode })
                .IsUnique();

            modelBuilder.Entity<DashboardData>()
                .Property(d => d.Value)
                .HasPrecision(18, 2);
        }
    }
}