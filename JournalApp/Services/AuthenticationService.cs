using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using JournalApp.Data;
using JournalApp.Entities;  
using Microsoft.EntityFrameworkCore;

namespace JournalApp.Services
{
    // Service for handling user authentication and registration
    public class AuthenticationService
    {
        private readonly AppDbContext _context;

        // Constructor injecting database context
        public AuthenticationService(AppDbContext context)
        {
            _context = context;
        }

        // Register a new user with validation
        public async Task<(bool Success, string Message, User? User)> RegisterAsync(string username, string email, string password)
        {
            try
            {
                // Validate username length
                if (string.IsNullOrWhiteSpace(username) || username.Length < 3)
                {
                    return (false, "Username must be at least 3 characters long.", null);
                }

                // Validate email format
                if (string.IsNullOrWhiteSpace(email) || !IsValidEmail(email))
                {
                    return (false, "Please provide a valid email address.", null);
                }

                // Validate password length
                if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
                {
                    return (false, "Password must be at least 6 characters long.", null);
                }

                // Check if username is already taken
                var existingUsername = await _context.Users
                    .FirstOrDefaultAsync(u => u.Username.ToLower() == username.ToLower());
                
                if (existingUsername != null)
                {
                    return (false, "Username already exists.", null);
                }

                // Check if email is already registered
                var existingEmail = await _context.Users
                    .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
                
                if (existingEmail != null)
                {
                    return (false, "Email already exists.", null);
                }

                // Create new user with hashed password
                var user = new User
                {
                    Username = username.Trim(),
                    Email = email.Trim().ToLower(),
                    PasswordHash = HashPassword(password),
                    CreatedAt = DateTime.Now,
                    LastLogin = DateTime.Now
                };

                // Save user to database
                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                return (true, "Registration successful!", user);
            }
            catch (Exception ex)
            {
                return (false, $"Registration failed: {ex.Message}", null);
            }
        }

        // Authenticate user login credentials
        public async Task<(bool Success, string Message, User? User)> LoginAsync(string username, string password)
        {
            try
            {
                // Validate input fields
                if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                {
                    return (false, "Username and password are required.", null);
                }

                // Find user by username
                var user = await _context.Users
                    .FirstOrDefaultAsync(u => u.Username.ToLower() == username.ToLower());

                if (user == null)
                {
                    return (false, "Invalid username or password.", null);
                }

                // Verify password hash
                if (!VerifyPassword(password, user.PasswordHash))
                {
                    return (false, "Invalid username or password.", null);
                }

                // Update last login timestamp
                user.LastLogin = DateTime.Now;
                await _context.SaveChangesAsync();

                return (true, "Login successful!", user);
            }
            catch (Exception ex)
            {
                return (false, $"Login failed: {ex.Message}", null);
            }
        }

        // Hash password using SHA256
        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }

        // Verify password against stored hash
        private bool VerifyPassword(string password, string hashedPassword)
        {
            var hashOfInput = HashPassword(password);
            return hashOfInput == hashedPassword;
        }

        // Validate email format
        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}