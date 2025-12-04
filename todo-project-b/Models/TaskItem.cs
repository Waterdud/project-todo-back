namespace todo_project_b.Models;

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime Deadline { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty; // essay, homework, practical, etc.
    public string Status { get; set; } = "pending"; // pending, in-progress, completed
    public string Comments { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    // Foreign key
    public int UserId { get; set; }
    public User User { get; set; } = null!;
}
