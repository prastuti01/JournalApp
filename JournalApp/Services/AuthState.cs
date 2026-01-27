namespace JournalApp.Services;

// Service for managing user authentication state across the application
public class AuthState
{
    // Event to notify subscribers when authentication state changes
    public event Action? OnChange;
    
    private bool _isAuthenticated;
    
    // Property indicating if user is currently authenticated
    public bool IsAuthenticated
    {
        get => _isAuthenticated;
        private set
        {
            _isAuthenticated = value;
            Notify();
        }
    }
    
    // Currently logged in user's username
    public string? CurrentUsername { get; private set; }
    
    // Currently logged in user's ID
    public int? CurrentUserId { get; private set; }
    
    // Currently logged in user's email
    public string? CurrentEmail { get; private set; }

    // Log in user and persist session data
    public void Login(int userId, string username, string email)
    {
        CurrentUserId = userId;
        CurrentUsername = username;
        CurrentEmail = email;
        IsAuthenticated = true;
        
        // Save to preferences for persistence across app restarts
        Preferences.Set("UserId", userId);
        Preferences.Set("Username", username);
        Preferences.Set("Email", email);
        Preferences.Set("IsAuthenticated", true);
    }

    // Log out user and clear session data
    public void Logout()
    {
        CurrentUserId = null;
        CurrentUsername = null;
        CurrentEmail = null;
        IsAuthenticated = false;
        
        // Clear saved preferences
        Preferences.Remove("UserId");
        Preferences.Remove("Username");
        Preferences.Remove("Email");
        Preferences.Remove("IsAuthenticated");
    }

    // Restore user session from saved preferences
    public void RestoreSession()
    {
        var isAuthenticated = Preferences.Get("IsAuthenticated", false);
        
        if (isAuthenticated)
        {
            CurrentUserId = Preferences.Get("UserId", 0);
            CurrentUsername = Preferences.Get("Username", string.Empty);
            CurrentEmail = Preferences.Get("Email", string.Empty);
            IsAuthenticated = true;
        }
    }

    // Notify all subscribers of state change
    private void Notify() => OnChange?.Invoke();
}