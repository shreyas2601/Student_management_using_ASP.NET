using CMART.GAMES.CORE;
using CMART.GAMES.SERVICE;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson; // for ObjectId validation

namespace CMART.GAMES.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentServices studentservice;
        private readonly ILogger<StudentController> _logger;

        public StudentController(IStudentServices studentservice, ILogger<StudentController> logger)
        {
            this.studentservice = studentservice;
            _logger = logger;
        }

        // GET: api/<StudentController>
        [HttpGet()]
        public ActionResult<List<Student>> Get()
        {
            _logger.LogInformation("Getting all students");
            _logger.LogWarning("This is a warning log example.");
            _logger.LogTrace("i am tracing");
            return studentservice.Get();
        }

        // GET api/<StudentController>/5
        [HttpGet("{id}")]
        public ActionResult<Student> Get(string id)
        {
            if (string.IsNullOrWhiteSpace(id) || !ObjectId.TryParse(id, out _))
            {
                return BadRequest("Invalid student id format.");
            }

            var student = studentservice.Get(id);
            if (student == null)
            {
                return NotFound($"Student with id = {id} was not found.");
            }

            return student;
        }

        // POST api/<StudentController>
        [HttpPost]
        public ActionResult<Student> Post([FromBody] Student student)
        {
            if (student == null)
            {
                return BadRequest("Student payload is required.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            studentservice.Create(student);
            return CreatedAtAction(nameof(Get), new { id = student.Id }, student);
        }

        // PUT api/<StudentController>/5
        [HttpPut("{id}")]
        public ActionResult<Student> Put(string id, [FromBody] Student student)
        {
            if (string.IsNullOrWhiteSpace(id) || !ObjectId.TryParse(id, out _))
            {
                return BadRequest("Invalid student id format.");
            }

            if (student == null)
            {
                return BadRequest("Student payload is required.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existingstudent = studentservice.Get(id);
            if (existingstudent == null)
            {
                return NotFound($"Student with id = {id} was not found.");
            }

            studentservice.Update(id, student);
            return NoContent();
        }

        // DELETE api/<StudentController>/5
        [HttpDelete("{id}")]
        public ActionResult<Student> Delete(string id)
        {
            if (string.IsNullOrWhiteSpace(id) || !ObjectId.TryParse(id, out _))
            {
                return BadRequest("Invalid student id format.");
            }

            var student = studentservice.Get(id);
            if (student == null)
            {
                return NotFound($"Student with id = {id} was not found.");
            }

            studentservice.Remove(student.Id);
            return Ok($"Student with id = {id} was deleted.");
        }
    }
}
