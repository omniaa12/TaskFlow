using Microsoft.AspNetCore.Mvc;
using TaskFlow.Data;
using TaskFlow.Models;

namespace TaskFlow.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        [HttpGet]
        public ActionResult<IEnumerable<TodoItem>> GetAllTasks()
        {
            return Ok(InMemoryDB.Tasks);
        }

        [HttpGet("{id:int}")]
        public ActionResult<TodoItem> GetTaskById(int id)
        {
            var task = InMemoryDB.Tasks.FirstOrDefault(t => t.Id == id);
            return task is null ? NotFound() : Ok(task);
        }

        [HttpPost]
        public ActionResult<TodoItem> CreateTask(TodoItem task)
        {
            if (string.IsNullOrWhiteSpace(task.Title))
            {
                return BadRequest("Title is required.");
            }

            task.Id = InMemoryDB.Tasks.Count == 0 ? 1 : InMemoryDB.Tasks.Max(t => t.Id) + 1;
            task.CreatedAt = DateTime.UtcNow;
            InMemoryDB.Tasks.Add(task);
            return CreatedAtAction(nameof(GetTaskById), new { id = task.Id }, task);
        }

        [HttpDelete("{id:int}")]
        public IActionResult DeleteTask(int id)
        {
            var task = InMemoryDB.Tasks.FirstOrDefault(t => t.Id == id);
            if (task is null)
            {
                return NotFound();
            }

            InMemoryDB.Tasks.Remove(task);
            return NoContent();
        }
    }
}
