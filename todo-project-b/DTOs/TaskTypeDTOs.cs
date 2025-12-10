namespace todo_project_b.DTOs;

public class TaskTypeDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
}

public class CreateTaskTypeRequest
{
    public string Name { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
}

public class UpdateTaskTypeRequest
{
    public string DisplayName { get; set; } = string.Empty;
}
