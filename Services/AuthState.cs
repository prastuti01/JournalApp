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

    public void Login(string username)
    {
        CurrentUsername = username;
        IsAuthenticated = true;
    }

    public void Logout()
    {
        CurrentUsername = null;
        IsAuthenticated = false;
    }

    private void Notify() => OnChange?.Invoke();
}