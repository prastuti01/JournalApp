using System;

namespace JournalApp.Services
{
    public class ThemeService
    {
        private string _currentTheme = "light";

        public string CurrentTheme
        {
            get => _currentTheme;
            private set
            {
                if (_currentTheme != value)
                {
                    _currentTheme = value;
                    OnThemeChanged?.Invoke();
                }
            }
        }

        public event Action? OnThemeChanged;

        public void ToggleTheme()
        {
            CurrentTheme = CurrentTheme == "light" ? "dark" : "light";
        }

        public void SetTheme(string theme)
        {
            if (theme == "light" || theme == "dark")
            {
                CurrentTheme = theme;
            }
        }
    }
}