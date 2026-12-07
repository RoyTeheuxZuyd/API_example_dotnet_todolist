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
        //we update description of a todo task
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] string description)
        {
            ToDoTask? task = ToDoTask.Read(id);

            if (task == null)
            {
                return NotFound();
            }

            task.UpdateTask(description);

            return NoContent();
        }

        // PUT: api/ToDo/5/finish
        //we update that a task is finished off
        [HttpPut("{id}/finish")]
        public IActionResult FinishTask(int id)
        {
            ToDoTask? task = ToDoTask.Read(id);

            if (task == null)
            {
                return NotFound();
            }

            task.FinishTask();

            return NoContent();
        }

        // PUT: api/ToDo/5/assign
        //we update todo task and add person to it
        [HttpPut("{id}/assign")]
        public IActionResult AssignPerson(int id, [FromBody] string name)
        {
            ToDoTask? task = ToDoTask.Read(id);

            if (task == null)
            {
                return NotFound();
            }

            bool result = task.AssignPerson(name);

            if (!result)
            {
                return BadRequest("Een afgeronde taak kan niet toegewezen worden.");
            }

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
