using SQLite;
using CampusConnect.Models;

namespace CampusConnect.Services;

/// <summary>
/// Handles all SQLite database operations for CampusConnect.
/// Database is created automatically on first run.
/// </summary>
public class DatabaseService
{
    private SQLiteAsyncConnection? _db;

    // Initializes the database — called automatically before every operation
    private async Task InitAsync()
    {
        if (_db != null) return;

        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "campusconnect.db3");
        _db = new SQLiteAsyncConnection(dbPath);
        await _db.CreateTableAsync<TaskItem>();
    }

    // Get all tasks
    public async Task<List<TaskItem>> GetTasksAsync()
    {
        await InitAsync();
        return await _db!.Table<TaskItem>().ToListAsync();
    }

    // Get tasks for a specific date
    public async Task<List<TaskItem>> GetTasksByDateAsync(DateTime date)
    {
        await InitAsync();
        var all = await _db!.Table<TaskItem>().ToListAsync();
        return all.Where(t => t.DueDate.Date == date.Date).ToList();
    }

    // Save a task (insert if new, update if existing)
    public async Task<int> SaveTaskAsync(TaskItem task)
    {
        await InitAsync();
        if (task.Id != 0)
            return await _db!.UpdateAsync(task);
        else
            return await _db!.InsertAsync(task);
    }

    // Delete a single task
    public async Task<int> DeleteTaskAsync(TaskItem task)
    {
        await InitAsync();
        return await _db!.DeleteAsync(task);
    }

    // Delete all tasks (used in Settings)
    public async Task DeleteAllTasksAsync()
    {
        await InitAsync();
        await _db!.DeleteAllAsync<TaskItem>();
    }
}
