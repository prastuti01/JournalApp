using Microsoft.EntityFrameworkCore;
using JournalApp.Models;

namespace JournalApp.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<JournalEntry> JournalEntries => Set<JournalEntry>();

        private readonly string _dbPath;

        public AppDbContext()
        {
            var folder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            _dbPath = Path.Combine(folder, "journal.db");
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlite($"Data Source={_dbPath}");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure JournalEntry entity
            modelBuilder.Entity<JournalEntry>(entity =>
            {
                // Set required properties
                entity.Property(e => e.Title)
                      .IsRequired()
                      .HasMaxLength(200);

                entity.Property(e => e.PrimaryMood)
                      .IsRequired()
                      .HasMaxLength(50);

                entity.Property(e => e.SecondaryMoods)
                      .HasMaxLength(200);

                entity.Property(e => e.Tags)
                      .HasMaxLength(500);

                entity.Property(e => e.CreatedAt)
                      .IsRequired();

                entity.Property(e => e.UpdatedAt)
                      .IsRequired();

                // Create index on CreatedAt for better query performance
                entity.HasIndex(e => e.CreatedAt)
                      .HasDatabaseName("IX_JournalEntries_CreatedAt");
            });
        }

        // Helper method to get entry for a specific date
        public async Task<JournalEntry?> GetEntryForDateAsync(DateTime date)
        {
            return await JournalEntries
                .FirstOrDefaultAsync(e => e.CreatedAt.Date == date.Date);
        }

        // Helper method to check if entry exists for a specific date
        public async Task<bool> HasEntryForDateAsync(DateTime date)
        {
            return await JournalEntries
                .AnyAsync(e => e.CreatedAt.Date == date.Date);
        }

        // Helper method to get all entries within a date range
        public async Task<List<JournalEntry>> GetEntriesInRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await JournalEntries
                .Where(e => e.CreatedAt.Date >= startDate.Date && e.CreatedAt.Date <= endDate.Date)
                .OrderByDescending(e => e.CreatedAt)
                .ToListAsync();
        }

        // Helper method to count entries in a date range
        public async Task<int> CountEntriesInRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await JournalEntries
                .CountAsync(e => e.CreatedAt.Date >= startDate.Date && e.CreatedAt.Date <= endDate.Date);
        }

        // Helper method for streak calculation
        public async Task<List<DateTime>> GetEntryDatesAsync()
        {
            return await JournalEntries
                .Select(e => e.CreatedAt.Date)
                .Distinct()
                .OrderByDescending(d => d)
                .ToListAsync();
        }
    }
}