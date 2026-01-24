namespace JournalApp.Services;

public class AuthState
{
    public event Action? OnChange;
    
    private bool _isAuthenticated;
    public bool IsAuthenticated
    {
        get => _isAuthenticated;
        private set
        {
            _isAuthenticated = value;
            Notify();
        }
    }
    
    public string? CurrentUsername { get; private set; }
    public int? CurrentUserId { get; private set; }
    public string? CurrentEmail { get; private set; }

    public void Login(int userId, string username, string email)
    {
        CurrentUserId = userId;
        CurrentUsername = username;
        CurrentEmail = email;
        IsAuthenticated = true;
        
        // Save to preferences for persistence
        Preferences.Set("UserId", userId);
        Preferences.Set("Username", username);
        Preferences.Set("Email", email);
        Preferences.Set("IsAuthenticated", true);
    }

    public void Logout()
    {
        CurrentUserId = null;
        CurrentUsername = null;
        CurrentEmail = null;
        IsAuthenticated = false;
        
        // Clear preferences
        Preferences.Remove("UserId");
        Preferences.Remove("Username");
        Preferences.Remove("Email");
        Preferences.Remove("IsAuthenticated");
    }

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

    private void Notify() => OnChange?.Invoke();
}