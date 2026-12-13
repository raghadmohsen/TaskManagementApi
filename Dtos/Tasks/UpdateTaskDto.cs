namespace TaskManagementApi.Dtos.Tasks
{
    public record UpdateTaskDto(
    string Title,
    string Priority,
    int? CategoryId,
    bool IsCompleted,
    DateTime? DueDate
    );
}
