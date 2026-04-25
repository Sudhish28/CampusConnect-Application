using Microsoft.Maui.Controls;
using CampusConnect.Models;
using CampusConnect.Services;

namespace CampusConnect.Views;

[QueryProperty(nameof(TaskId), "taskId")]
public partial class EditTaskPage : ContentPage
{
    private readonly DatabaseService _db;
    private TaskItem? _task;

    public string TaskId { get; set; } = string.Empty;

    public EditTaskPage(DatabaseService db)
    {
        InitializeComponent();
        _db = db;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (!string.IsNullOrEmpty(TaskId) && int.TryParse(TaskId, out int id))
        {
            var tasks = await _db.GetTasksAsync();
            _task = tasks.FirstOrDefault(t => t.Id == id);

            if (_task != null)
            {
                TitleEntry.Text       = _task.Title;
                DescriptionEntry.Text = _task.Description;
                DueDatePicker.Date    = _task.DueDate;
                CourseEntry.Text      = _task.CourseName;
                CompletedCheckBox.IsChecked = _task.IsCompleted;
            }
        }
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TitleEntry.Text))
        {
            await DisplayAlert("Error", "Please enter a task title.", "OK");
            return;
        }

        if (_task != null)
        {
            _task.Title       = TitleEntry.Text.Trim();
            _task.Description = DescriptionEntry.Text?.Trim() ?? string.Empty;
            _task.DueDate     = DueDatePicker.Date;
            _task.CourseName  = CourseEntry.Text?.Trim() ?? string.Empty;
            _task.IsCompleted = CompletedCheckBox.IsChecked;

            await _db.SaveTaskAsync(_task);
            await DisplayAlert("Success", "Task updated successfully!", "OK");
            await Shell.Current.GoToAsync("..");
        }
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert(
            "Delete Task",
            "Are you sure you want to delete this task?",
            "Yes, Delete",
            "Cancel");

        if (confirm && _task != null)
        {
            await _db.DeleteTaskAsync(_task);
            await Shell.Current.GoToAsync("..");
        }
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}
