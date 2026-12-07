using Microsoft.AspNetCore.Mvc;
using ToDoListModel.Models;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ToDoAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ToDoController : ControllerBase
    {
        // GET: api/<ToDoController>
        //get all todo in a big list
        [HttpGet]
        public ActionResult<List<ToDoTask>> Get()
        {
            return Ok(ToDoTask.ReadAll());
        }

        // GET api/<ToDoController>/5
        //get specific todo by id
        [HttpGet("{id}")]
        public ActionResult<ToDoTask> Get(int id)
        {
            ToDoTask? task = ToDoTask.Read(id);

            if (task == null)
            {
                return NotFound();
            }

            return Ok(task);
        }

        // POST api/<ToDoController>
        //create a new todo
        [HttpPost]
        public ActionResult<ToDoTask> Post([FromBody] string description)
        {
            ToDoTask task = new ToDoTask(description);
            task.Create();

            return CreatedAtAction(nameof(Get), new { id = task.Id }, task);
        }

        // PUT api/<ToDoController>/5
        //we update description and name and use an existing id for this
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] ToDoTask updatedTask)
        {
            ToDoTask? task = ToDoTask.Read(id);

            if (task == null)
            {
                return NotFound();
            }

            task.UpdateTask(updatedTask.Description, updatedTask.AssignedName);

            return NoContent();
        }

        // DELETE api/<ToDoController>/5
        //it is similar to a specific get but then we delete after
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            ToDoTask? task = ToDoTask.Read(id);

            if (task == null)
            {
                return NotFound();
            }

            task.Delete();

            return NoContent();
        }
    }
}
