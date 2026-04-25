using Microsoft.Maui.Controls;
using CampusConnect.Services;

namespace CampusConnect.Views;

public partial class SettingsPage : ContentPage
{
    private readonly DatabaseService _db;

    public SettingsPage(DatabaseService db)
    {
        InitializeComponent();
        _db = db;

        // Restore saved settings
        DarkModeSwitch.IsToggled =
            Microsoft.Maui.Controls.Application.Current!.UserAppTheme == AppTheme.Dark;
        NotificationsSwitch.IsToggled = Preferences.Get("notifications_enabled", false);

        // Show user account info
        UserNameLabel.Text  = "Name: "  + Preferences.Get("user_name",  "Not set");
        UserEmailLabel.Text = "Email: " + Preferences.Get("user_email", "Not set");
    }

    private void OnDarkModeToggled(object sender, ToggledEventArgs e)
    {
        Microsoft.Maui.Controls.Application.Current!.UserAppTheme =
            e.Value ? AppTheme.Dark : AppTheme.Light;
        Preferences.Set("theme_dark", e.Value);
    }

    private async void OnNotificationsToggled(object sender, ToggledEventArgs e)
    {
        Preferences.Set("notifications_enabled", e.Value);

        if (e.Value)
        {
            var tasks = await _db.GetTasksAsync();
            var upcoming = tasks.Where(t =>
                !t.IsCompleted && t.DueDate > DateTime.Now).ToList();

            await DisplayAlert("Notifications On",
                upcoming.Any()
                    ? $"Reminders enabled for {upcoming.Count} upcoming task(s)."
                    : "Notifications enabled. Add tasks to receive reminders.",
                "OK");
        }
        else
        {
            await DisplayAlert("Notifications Off",
                "Task reminders have been disabled.", "OK");
        }
    }

    private async void OnClearDataClicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert(
            "Clear All Data",
            "Are you sure? This will permanently delete ALL your tasks.",
            "Yes, Delete Everything",
            "Cancel");

        if (confirm)
        {
            await _db.DeleteAllTasksAsync();
            await DisplayAlert("Done", "All data cleared successfully.", "OK");
        }
    }
}
