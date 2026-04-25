using Microsoft.Maui.Controls;
using CampusConnect.Models;
using CampusConnect.Services;

namespace CampusConnect.Views;

public partial class AddTaskPage : ContentPage
{
    private readonly DatabaseService _db;

    public AddTaskPage(DatabaseService db)
    {
        InitializeComponent();
        _db = db;
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        // Validate required field
        if (string.IsNullOrWhiteSpace(TitleEntry.Text))
        {
            await DisplayAlert("Missing Info", "Please enter a task title.", "OK");
            return;
        }

        // Build the task object
        var task = new TaskItem
        {
            Title       = TitleEntry.Text.Trim(),
            Description = DescriptionEntry.Text?.Trim() ?? string.Empty,
            DueDate     = DueDatePicker.Date,
            CourseName  = CourseEntry.Text?.Trim() ?? string.Empty,
            IsCompleted = false
        };

        // Save to SQLite database
        await _db.SaveTaskAsync(task);

        await DisplayAlert("Success", "Task saved successfully!", "OK");

        // Go back to dashboard
        await Shell.Current.GoToAsync("..");
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}
