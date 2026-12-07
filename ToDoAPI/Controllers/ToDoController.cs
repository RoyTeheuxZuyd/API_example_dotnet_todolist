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
        [HttpGet]
        public ActionResult<List<ToDoTask>> Get()
        {
            return Ok(ToDoTask.ReadAll());
        }

        // GET api/<ToDoController>/5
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
        [HttpPost]
        public ActionResult<ToDoTask> Post([FromBody] string description)
        {
            ToDoTask task = new ToDoTask(description);
            task.Create();

            return CreatedAtAction(nameof(Get), new { id = task.Id }, task);
        }

        // PUT api/<ToDoController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<ToDoController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
