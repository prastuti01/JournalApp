using System;
using System.Collections.Generic;

namespace JournalApp.Models
{
    public class JournalEntry
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Content { get; set; } = string.Empty;

        public string PrimaryMood { get; set; } = string.Empty;

        // Stored as comma-separated values
        public string SecondaryMoods { get; set; } = string.Empty;

        public string Tags { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}