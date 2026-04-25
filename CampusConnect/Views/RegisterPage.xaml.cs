using Microsoft.Maui.Controls;

namespace CampusConnect.Views;

public partial class RegisterPage : ContentPage
{
    public RegisterPage()
    {
        InitializeComponent();
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        // Validate all fields
        if (string.IsNullOrWhiteSpace(NameEntry.Text))
        {
            await DisplayAlert("Error", "Please enter your full name.", "OK");
            return;
        }
        if (string.IsNullOrWhiteSpace(EmailEntry.Text))
        {
            await DisplayAlert("Error", "Please enter your email.", "OK");
            return;
        }
        if (string.IsNullOrWhiteSpace(PasswordEntry.Text) || PasswordEntry.Text.Length < 6)
        {
            await DisplayAlert("Error", "Password must be at least 6 characters.", "OK");
            return;
        }
        if (PasswordEntry.Text != ConfirmPasswordEntry.Text)
        {
            await DisplayAlert("Error", "Passwords do not match.", "OK");
            return;
        }

        // Save user preferences locally
        Preferences.Set("user_name", NameEntry.Text.Trim());
        Preferences.Set("user_email", EmailEntry.Text.Trim());
        Preferences.Set("user_password", PasswordEntry.Text);
        Preferences.Set("is_registered", true);

        await DisplayAlert("Success", $"Account created for {NameEntry.Text}! Please login.", "OK");

        // Go back to login
        await Shell.Current.GoToAsync("//LoginPage");
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//LoginPage");
    }
}
