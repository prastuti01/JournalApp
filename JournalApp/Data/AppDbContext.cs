using Microsoft.EntityFrameworkCore;
using JournalApp.Models;
using JournalApp.Entities;  

namespace JournalApp.Data
{
    // Database context for managing journal entries and users
    public class AppDbContext : DbContext
    {
        // Journal entries table
        public DbSet<JournalEntry> JournalEntries => Set<JournalEntry>();
        // Users table
        public DbSet<User> Users => Set<User>();
        
        // Path to the SQLite database file
        private readonly string _dbPath;

        // Constructor sets up database path in local app data folder
        public AppDbContext()
        {
            var folder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            _dbPath = Path.Combine(folder, "journal.db");
        }

        // Configure database connection to use SQLite
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlite($"Data Source={_dbPath}");
            }
        }

        // Configure entity models and relationships
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Ensure unique username constraint
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();
            
            // Ensure unique email constraint
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();
        }
    }
}