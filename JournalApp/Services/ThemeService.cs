using System;

namespace JournalApp.Services
{
    // Service for managing application theme (light/dark mode)
    public class ThemeService
    {
        // Preference key for storing theme selection
        private const string ThemePreferenceKey = "app_theme";
        private string _currentTheme;

        // Constructor loads saved theme or defaults to light mode
        public ThemeService()
        {
            // Load saved theme on initialization, default to "light" if not found
            _currentTheme = Preferences.Get(ThemePreferenceKey, "light");
        }

        // Current active theme
        public string CurrentTheme
        {
            get => _currentTheme;
            private set
            {
                if (_currentTheme != value)
                {
                    _currentTheme = value;
                    // Save theme preference for persistence
                    Preferences.Set(ThemePreferenceKey, value);
                    OnThemeChanged?.Invoke();
                }
            }
        }

        // Event to notify subscribers when theme changes
        public event Action? OnThemeChanged;

        // Toggle between light and dark themes
        public void ToggleTheme()
        {
            CurrentTheme = CurrentTheme == "light" ? "dark" : "light";
        }

        // Set specific theme (light or dark)
        public void SetTheme(string theme)
        {
            if (theme == "light" || theme == "dark")
            {
                CurrentTheme = theme;
            }
        }
    }
}