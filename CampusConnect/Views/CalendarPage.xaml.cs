using Microsoft.Maui.Controls;
using CampusConnect.Services;

namespace CampusConnect.Views;

public partial class CalendarPage : ContentPage
{
    private readonly DatabaseService _db;

    public CalendarPage(DatabaseService db)
    {
        InitializeComponent();
        _db = db;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        // Load today's tasks by default
        await LoadTasksForDate(DateTime.Today);
        SelectedDateLabel.Text = $"Tasks for {DateTime.Today:MMMM dd, yyyy}";
    }

    private async void OnDateSelected(object sender, DateChangedEventArgs e)
    {
        await LoadTasksForDate(e.NewDate);
        SelectedDateLabel.Text = $"Tasks for {e.NewDate:MMMM dd, yyyy}";
    }

    private async Task LoadTasksForDate(DateTime date)
    {
        var tasks = await _db.GetTasksByDateAsync(date);
        DayTasksCollection.ItemsSource = tasks;
    }
}
