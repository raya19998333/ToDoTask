using Microsoft.AspNetCore.Mvc;
using todotask.Context;
using todotask.Models;

namespace ToDoTask.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskCategoryController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public TaskCategoryController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public ActionResult<TaskCategory> Get()
        {
            var cats = _db.taskCategories.ToList();
            if (cats.Count() > 0)
            {
                return Ok(cats);
            }
            return Ok("No Data Found");
        }

        [HttpPost]
        public ActionResult<TaskCategory> Post(TaskCategory obj)
        {
            if (ModelState.IsValid)
            {
                _db.taskCategories.Add(obj);
                _db.SaveChanges();
                return Ok(obj);
            }
            return BadRequest(ModelState);
        }

        [HttpGet("{id}")]
        public ActionResult<TaskCategory> Get(int id)
        {
            var category = _db.taskCategories.FirstOrDefault(c => c.Id == id);
            if (category == null)
            {
                return NotFound();
            }

            return Ok(category);
        }

        [HttpPut]
        public ActionResult<TaskCategory> Put(TaskCategory obj)
        {
            if (obj == null)
            {
                return BadRequest("TaskCategory parameter is required.");
            }

            var existingCategory = _db.taskCategories.FirstOrDefault(c => c.Id == obj.Id);
            if (existingCategory == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            existingCategory.Name = obj.Name;
            existingCategory.CreatedAt = obj.CreatedAt;
            // Update other properties as needed

            _db.SaveChanges();
            return Ok(existingCategory);
        }
        [HttpDelete("{id}")]
        public ActionResult<TaskCategory> Delete(int id)
        {
            var category = _db.taskCategories.FirstOrDefault(c => c.Id == id);
            if (category == null)
            {
                return NotFound();
            }

            _db.taskCategories.Remove(category);
            _db.SaveChanges();
            return Ok(category);
        }
        }
}
