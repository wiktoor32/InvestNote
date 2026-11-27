namespace InvestNote
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
        }

        private void OnThemeSwitchClicked(object sender, EventArgs e)
        {
            var app = Application.Current;

            if (app is null)
            {
                return;
            }

            if (app.RequestedTheme == AppTheme.Light)
            {
                app.UserAppTheme = AppTheme.Dark;
            }
            else
            {
                app.UserAppTheme = AppTheme.Light;
            }

            Preferences.Default.Set("AppTheme", app.UserAppTheme.ToString());
        }
    }
}
