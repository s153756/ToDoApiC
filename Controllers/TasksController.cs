using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;

namespace TodoAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TasksController : ControllerBase
    {
        private static List<TodoItem> tasks = new List<TodoItem>();
        private static int nextId = 1;

        [HttpGet]
        public ActionResult<List<TodoItem>> GetAll()
        {
            return Ok(tasks);
        }

        [HttpGet("{id}")]
        public ActionResult<TodoItem> GetById(int id)
        {
            var task = tasks.FirstOrDefault(t => t.Id == id);
            if (task == null)
                return NotFound();
            
            return Ok(task);
        }

        [HttpPost]
        public ActionResult<TodoItem> Create(CreateTaskRequest request)
        {
            var task = new TodoItem
            {
                Id = nextId++,
                Title = request.Title,
                Description = request.Description,
                Priority = request.Priority,
                CreatedDate = DateTime.Now,
                IsCompleted = false
            };

            tasks.Add(task);
            return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
        }

        [HttpPut("{id}")]
        public ActionResult Update(int id, UpdateTaskRequest request)
        {
            var task = tasks.FirstOrDefault(t => t.Id == id);
            if (task == null)
                return NotFound();

            if (!string.IsNullOrWhiteSpace(request.Title))
                task.Title = request.Title;
            
            if (request.Description != null)
                task.Description = request.Description;
            
            if (request.Priority.HasValue)
                task.Priority = request.Priority.Value;

            return NoContent();
        }

        [HttpPut("{id}/complete")]
        public ActionResult Complete(int id)
        {
            var task = tasks.FirstOrDefault(t => t.Id == id);
            if (task == null)
                return NotFound();

            task.IsCompleted = true;
            task.CompletedDate = DateTime.Now;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var task = tasks.FirstOrDefault(t => t.Id == id);
            if (task == null)
                return NotFound();

            tasks.Remove(task);
            return NoContent();
        }
    }

    public class TodoItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public Priority Priority { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime? CompletedDate { get; set; }
    }

    public class CreateTaskRequest
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public Priority Priority { get; set; } = Priority.Medium;
    }

    public class UpdateTaskRequest
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public Priority? Priority { get; set; }
    }

    public enum Priority
    {
        Low = 1,
        Medium = 2,
        High = 3
    }
}
