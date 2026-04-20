namespace TaskManager.API.Models;

public class TaskItem
{
    public int Id { get; set; }
    public required string Title { get; set; } // 'required' memastikan title tidak null
    public bool IsCompleted { get; set; } = false;
}