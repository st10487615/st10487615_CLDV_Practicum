using Microsoft.EntityFrameworkCore;
using st10487615.Shared.Models;

namespace st10487615.Mvc.Data
{
    public class DBContext : DbContext
    {
        public DBContext(DbContextOptions<DBContext> options) : base(options) { }
        public DbSet<ProcessedEvent> ProcessedEvents { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ProcessedEvent>().HasKey(e => e.Id);
            modelBuilder.Entity<ProcessedEvent>().HasIndex(e => e.EventId);
            modelBuilder.Entity<ProcessedEvent>().HasIndex(e => e.ProcessedAt);
            base.OnModelCreating(modelBuilder);
        }
    }
}
