using Microsoft.AspNetCore.Mvc;
using todotask.Context;
using todotask.Models;
using Microsoft.AspNetCore.Http;
namespace ToDoTask.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class TodoTaskController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public TodoTaskController(ApplicationDbContext db)
        {
            _db = db;
        }


        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        //[ProducesResponseType(StatusCodes.Status404NotFound)]
        public ActionResult<TodoTask> Get()
        {
            var todo = _db.todoTasks.ToList();
            if (todo.Count() > 0)
            {
                return Ok(todo);
            }
            return Ok("No Data Found");
        }
    }
}