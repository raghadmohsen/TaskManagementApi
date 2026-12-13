namespace TaskManagementApi.Dtos.Tasks
{
    public record CreateTaskDto(
    string Title,
    string? Priority = "Low",
    int? CategoryId = null,
    bool IsCompleted = false,
    DateTime? DueDate = null
);
}
