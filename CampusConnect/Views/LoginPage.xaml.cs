using Microsoft.Maui.Controls;

namespace CampusConnect.Views;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(EmailEntry.Text) ||
            string.IsNullOrWhiteSpace(PasswordEntry.Text))
        {
            await DisplayAlert("Error", "Please enter your email and password.", "OK");
            return;
        }

        string savedEmail = Preferences.Get("user_email", string.Empty);
        string savedPassword = Preferences.Get("user_password", string.Empty);
        bool isRegistered = Preferences.Get("is_registered", false);

        if (!isRegistered)
        {
            await DisplayAlert("No Account",
                "No account found. Please register first.", "OK");
            return;
        }

        if (EmailEntry.Text.Trim() == savedEmail &&
            PasswordEntry.Text == savedPassword)
        {
            // ← this takes user to the Tab Bar (Dashboard)
            await Shell.Current.GoToAsync("//Home");
        }
        else
        {
            await DisplayAlert("Error", "Incorrect email or password.", "OK");
        }
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("RegisterPage");
    }
}