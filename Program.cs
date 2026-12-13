using Microsoft.EntityFrameworkCore;
using TaskManagementApi.Data;
using TaskManagementApi.Models;
using TaskManagementApi.Dtos.Tasks;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddValidation();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    if (!await db.Tasks.AnyAsync())
    {
        db.Tasks.AddRange(
            new TaskItem { Title = "Task 1", IsCompleted = false, Priority = "High", CreatedAt = DateTime.UtcNow },
            new TaskItem { Title = "Task 2", IsCompleted = true, CompletedAt = DateTime.UtcNow, Priority = "Medium", CreatedAt = DateTime.UtcNow },
            new TaskItem { Title = "Task 3", IsCompleted = false, Priority = "Low", CreatedAt = DateTime.UtcNow }
        );

        await db.SaveChangesAsync();
    }
}

app.UseHttpsRedirection();
app.UseDefaultFiles();
app.UseStaticFiles();


var tasks = app.MapGroup("/api/tasks");

// Get all tasks
tasks.MapGet("/", async (bool? isCompleted, AppDbContext db) =>
{
    var query = db.Tasks.AsQueryable();

    if (isCompleted.HasValue)
    {
        query = query.Where(t => t.IsCompleted == isCompleted.Value);
    }

    var allTasks = await query
        .Select(t => new TaskDto(
            t.Id,
            t.Title,
            t.IsCompleted,
            t.Priority,
            t.CategoryId,
            t.DueDate
        ))
        .ToListAsync();
    return Results.Ok(allTasks);
});

// Get task by ID
tasks.MapGet("/{id:int}", async (int id, AppDbContext db) =>
{
    var task = await db.Tasks
        .Where(t => t.Id == id)
        .Select(t => new TaskDto(
            t.Id,
            t.Title,
            t.IsCompleted,
            t.Priority,
            t.CategoryId,
            t.DueDate
        ))
        .FirstOrDefaultAsync();

    if (task == null)
        return Results.NotFound();

    return Results.Ok(task);
});

// Add a Task
tasks.MapPost("/", async (CreateTaskDto dto, AppDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(dto.Title))
        return Results.BadRequest("Title is required.");

    if (dto.Title.Length > 50)
        return Results.BadRequest("Title must not exceed 50 characters.");

    var task = new TaskItem
    {
        Title = dto.Title,
        Priority = dto.Priority ?? "Low",
        CategoryId = dto.CategoryId,
        DueDate = dto.DueDate,
        CreatedAt = DateTime.UtcNow,
        IsCompleted = dto.IsCompleted,
        CompletedAt = dto.IsCompleted ? DateTime.UtcNow : null
    };

    db.Tasks.Add(task);

    await db.SaveChangesAsync();

    return Results.Created($"/api/tasks/{task.Id}", task);
});

// Update a Task
tasks.MapPut("/{id:int}", async (int id, UpdateTaskDto dto, AppDbContext db) =>
{
    var task = await db.Tasks.FindAsync(id);

    if (task == null)
        return Results.NotFound();

    if (string.IsNullOrWhiteSpace(dto.Title))
        return Results.BadRequest("Title is required.");

    if (dto.Title.Length > 50)
        return Results.BadRequest("Title must not exceed 50 characters.");

    task.Title = dto.Title;
    task.Priority = dto.Priority;
    task.CategoryId = dto.CategoryId;
    task.DueDate = dto.DueDate;

    if (!task.IsCompleted && dto.IsCompleted)
        task.CompletedAt = DateTime.UtcNow;
    else if (!dto.IsCompleted)
        task.CompletedAt = null;

    task.IsCompleted = dto.IsCompleted;

    await db.SaveChangesAsync();

    return Results.NoContent();
});

// Delete a Task
tasks.MapDelete("/{id:int}", async (int id, AppDbContext db) =>
{
    var task = await db.Tasks.FindAsync(id);
    if (task is null) 
        return Results.NotFound();

    db.Tasks.Remove(task);

    await db.SaveChangesAsync();
    return Results.NoContent();
});

// Complete a Task
tasks.MapPatch("/{id:int}/complete", async (int id, AppDbContext db) =>
{
    var task = await db.Tasks.FindAsync(id);

    if (task == null)
        return Results.NotFound();

    if (!task.IsCompleted)
    {
        task.IsCompleted = true;
        task.CompletedAt = DateTime.UtcNow;

        await db.SaveChangesAsync();
    }

    return Results.NoContent();
});

app.Run();
