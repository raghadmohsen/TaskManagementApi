//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;
//using TaskManagementApi.Data;
//using TaskManagementApi.Models;

//namespace TaskManagementApi.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class TasksController : ControllerBase
//    {
//        private readonly AppDbContext _context;

//        public TasksController(AppDbContext context)
//        {
//            _context = context;
//        }

//        [HttpGet]
//        public async Task<ActionResult> GetTasks()
//        {
//            var tasks = await _context.Tasks.ToListAsync();
//            return Ok(tasks);
//        }

//        [HttpPost]
//        public async Task<IActionResult> CreateTask(TaskItem task)
//        {
//            task.CompletedAt = DateTime.UtcNow;
//            _context.Tasks.Add(task);
//            await _context.SaveChangesAsync();
//            return StatusCode(201, task);
//        }
//    }
//}
