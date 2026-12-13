namespace TaskManagementApi.Dtos.Tasks
{
    public record TaskDto(
    int Id,
    string Title,
    bool IsCompleted,
    string Priority,
    int? CategoryId,
    DateTime? DueDate
    );
}
