using Microsoft.Maui.Controls;
using CampusConnect.Models;
using CampusConnect.Services;

namespace CampusConnect.Views;

public partial class DashboardPage : ContentPage
{
    private readonly DatabaseService _db;

    public DashboardPage(DatabaseService db)
    {
        InitializeComponent();
        _db = db;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadTasksAsync();
    }

    private async Task LoadTasksAsync()
    {
        var tasks = await _db.GetTasksAsync();
        TasksCollection.ItemsSource = tasks
            .OrderBy(t => t.DueDate)
            .ToList();
    }

    // Tap a task to go to Edit page
    private async void OnTaskSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is TaskItem selectedTask)
        {
            // Clear selection so user can tap again
            TasksCollection.SelectedItem = null;
            await Shell.Current.GoToAsync($"EditTaskPage?taskId={selectedTask.Id}");
        }
    }

    private async void OnAddTaskClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("AddTaskPage");
    }

    private async void OnTaskCheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        if (sender is CheckBox checkBox && checkBox.BindingContext is TaskItem task)
        {
            task.IsCompleted = e.Value;
            await _db.SaveTaskAsync(task);
            await LoadTasksAsync();
        }
    }
}
