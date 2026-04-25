using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CITTADB_MVC.Models;
using Microsoft.EntityFrameworkCore;

namespace CITTADB_MVC.Data
{
    public class ErpDbContext : DbContext
    {
        public ErpDbContext(DbContextOptions<ErpDbContext> options) : base(options)
        {

        }
        public DbSet<Citta001> Citta001 { get; set; }
        public DbSet<TabTrainDefault> tabTrainDefaults { get; set; }
        public DbSet<RepColumn> repColumns { get; set; }
        public DbSet<DynamicQueryResult> dynamicQueryResults { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Citta001>().ToTable("citta_001", t => t.ExcludeFromMigrations());
            modelBuilder.Entity<TabTrainDefault>().ToTable("tab_train_default", t => t.ExcludeFromMigrations());
            modelBuilder.Entity<DynamicQueryResult>().HasNoKey();

        }

    }
}