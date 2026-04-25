using SQLite;

namespace CampusConnect.Models;

public class TaskItem
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime DueDate { get; set; } = DateTime.Now;
    public string CourseName { get; set; } = string.Empty;
    public bool IsCompleted { get; set; } = false;
}
