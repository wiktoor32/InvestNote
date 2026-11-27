#if WINDOWS
using Microsoft.Maui.Platform;
#endif

namespace InvestNote
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            var savedTheme = Preferences.Default.Get("AppTheme", "Light");

            if (savedTheme == "Dark")
            {
                UserAppTheme = AppTheme.Dark;
            }
            else
            {
                UserAppTheme = AppTheme.Light;
            }
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = new Window(new AppShell())
            {
                Title = "InvestNote"
            };

#if WINDOWS
            window.TitleBar = new TitleBar
            {
                Title = "InvestNote",
                Style = (Style)Resources["InvestNoteTitleBarStyle"]
            };

            window.Created += (sender, e) =>
            {
                ConfigureWindowButtons(window);
                RequestedThemeChanged += OnThemeChanged;
            };

            window.Activated += (sender, e) =>
            {
                ConfigureWindowButtons(window);
            };

            window.Destroying += (sender, e) =>
            {
                RequestedThemeChanged -= OnThemeChanged;
            };

            void OnThemeChanged(object? sender, AppThemeChangedEventArgs e)
            {
                ConfigureWindowButtons(window);
            }
#endif

            return window;
        }

#if WINDOWS
private void ConfigureWindowButtons(Window window)
{
    if (window.Handler?.PlatformView is not Microsoft.UI.Xaml.Window nativeWindow)
    {
        return;
    }

    nativeWindow.DispatcherQueue.TryEnqueue(
        Microsoft.UI.Dispatching.DispatcherQueuePriority.Low,
        () =>
        {
            if (window.Handler?.PlatformView is not Microsoft.UI.Xaml.Window currentWindow)
            {
                return;
            }

            if (!Microsoft.UI.Windowing.AppWindowTitleBar.IsCustomizationSupported())
            {
                return;
            }

            var titleBar = currentWindow.AppWindow.TitleBar;

            var foregroundColor =
                (Color)Resources["TitleBarForegroundColor"];

            var inactiveForegroundColor =
                RequestedTheme == AppTheme.Dark
                    ? (Color)Resources["DarkTitleBarInactiveForegroundColor"]
                    : (Color)Resources["LightTitleBarInactiveForegroundColor"];

            var hoverColor =
                (Color)Resources["TitleBarButtonHoverColor"];

            var pressedColor =
                (Color)Resources["TitleBarButtonPressedColor"];

            // Foreground colors
            titleBar.ButtonForegroundColor = foregroundColor.ToWindowsColor();
            titleBar.ButtonHoverForegroundColor = foregroundColor.ToWindowsColor();
            titleBar.ButtonPressedForegroundColor = foregroundColor.ToWindowsColor();
            titleBar.ButtonInactiveForegroundColor = inactiveForegroundColor.ToWindowsColor();

            // Background colors
            titleBar.ButtonBackgroundColor = Colors.Transparent.ToWindowsColor();
            titleBar.ButtonInactiveBackgroundColor = Colors.Transparent.ToWindowsColor();
            titleBar.ButtonHoverBackgroundColor = hoverColor.ToWindowsColor();
            titleBar.ButtonPressedBackgroundColor = pressedColor.ToWindowsColor();
        });
}
#endif
    }
}