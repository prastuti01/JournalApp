using System;

namespace JournalApp.Models
{
    // Journal entry model representing a single journal post
    public class JournalEntry
    {
        // Primary key for the journal entry
        public int Id { get; set; }
        
        // Foreign key linking to the user who created this entry
        public int? UserId { get; set; } 
        
        // Title of the journal entry
        public string Title { get; set; } = string.Empty;
        
        // Main content of the journal entry
        public string Content { get; set; } = string.Empty;
        
        // Primary mood associated with this entry
        public string PrimaryMood { get; set; } = string.Empty;
        
        // Additional moods for this entry
        public string SecondaryMoods { get; set; } = string.Empty;
        
        // Tags for categorizing the entry
        public string Tags { get; set; } = string.Empty;
        
        // Timestamp when the entry was created
        public DateTime CreatedAt { get; set; }
        
        // Timestamp when the entry was last updated
        public DateTime UpdatedAt { get; set; }
    }
}