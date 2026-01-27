using System;
using System.ComponentModel.DataAnnotations;

namespace JournalApp.Entities
{
    // User entity representing registered users in the application
    public class User
    {
        // Primary key for the user
        public int Id { get; set; }
        
        // Username with minimum length requirement
        [Required]
        [MinLength(3)]
        public string Username { get; set; } = string.Empty;
        
        // Email address with validation
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
        
        // Hashed password for secure storage
        [Required]
        public string PasswordHash { get; set; } = string.Empty;
        
        // Account creation timestamp
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        // Last login timestamp
        public DateTime LastLogin { get; set; }
    }
}