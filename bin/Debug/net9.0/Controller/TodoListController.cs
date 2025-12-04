using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace TodoApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoListController : ControllerBase
    {
        private static List<string> tasks = new List<string>();

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(tasks);
        }

        [HttpPost]
        public IActionResult Post([FromBody] string task)
        {
            if (string.IsNullOrEmpty(task)) return BadRequest("Task cannot be empty.");
            tasks.Add(task);
            return Ok();
        }

        [HttpDelete("{task}")]
        public IActionResult Delete(string task)
        {
            var taskToRemove = tasks.FirstOrDefault(t => t == task);
            if (taskToRemove == null) return NotFound();
            tasks.Remove(taskToRemove);
            return Ok();
        }
    }
}
