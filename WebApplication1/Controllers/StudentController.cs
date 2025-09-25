using CMART.GAMES.CORE;
using CMART.GAMES.SERVICE;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson; // for ObjectId validation

namespace CMART.GAMES.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // All endpoints require authentication
    public class StudentController : ControllerBase
    {
        private readonly IStudentServices studentservice;
        private readonly ILogger<StudentController> _logger;
        // Constructor with dependency injection for student services and logger

        public StudentController(IStudentServices studentservice, ILogger<StudentController> logger)
        {
            this.studentservice = studentservice;
            _logger = logger;
        }

        // GET: api/Student
        [HttpGet]
        [Authorize(Roles = "Admin,Moderator,ReadOnly")]
        public ActionResult<List<Student>> Get()
        {
            _logger.LogInformation("Fetching all students");
            var students = studentservice.Get();
            _logger.LogInformation("Retrieved {Count} students", students?.Count ?? 0);
            return students;
        }

        // GET api/Student/5
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin,Moderator,ReadOnly")]
       
        public ActionResult<Student> Get(string id)
        // Fetch a specific student by ID
        {
            _logger.LogInformation("Fetching student with id = {Id}", id);

            if (string.IsNullOrWhiteSpace(id) || !ObjectId.TryParse(id, out _))
            {
                _logger.LogWarning("Invalid student id format provided: {Id}", id);
                return BadRequest("Invalid student id format.");
            }
            // Validate the id format
            var student = studentservice.Get(id);
            if (student == null)
            {
                _logger.LogWarning("Student not found for id = {Id}", id);
                return NotFound($"Student with id = {id} was not found.");
            }

            _logger.LogInformation("Student with id = {Id} retrieved successfully", id);
            return student;
        }

        // POST api/Student
        [HttpPost]
        [Authorize(Roles = "Admin,Moderator")]
        public ActionResult<Student> Post([FromBody] Student student)
        // Create a new student
        {
            _logger.LogInformation("Creating a new student");
            // Check if the student object is null
            if (student == null)
            {
                _logger.LogWarning("Student payload was null");
                return BadRequest("Student payload is required.");
            }
            // Validate the incoming student object
            if (!ModelState.IsValid)
            {// Log the model state errors for debugging
                _logger.LogWarning("Invalid model state when creating student: {@ModelState}", ModelState);
                return BadRequest(ModelState);
            }
            // Create the student
            studentservice.Create(student);
            _logger.LogInformation("Student with id = {Id} created successfully", student.Id);

            return CreatedAtAction(nameof(Get), new { id = student.Id }, student);
        }

        // PUT api/Student/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,Moderator")]
        public ActionResult<Student> Put(string id, [FromBody] Student student)
        // Update an existing student
        {
            _logger.LogInformation("Updating student with id = {Id}", id);

            if (string.IsNullOrWhiteSpace(id) || !ObjectId.TryParse(id, out _))
            {
                _logger.LogWarning("Invalid student id format provided for update: {Id}", id);
                return BadRequest("Invalid student id format.");
            }

            if (student == null)
            {
                _logger.LogWarning("Student payload was null during update for id = {Id}", id);
                return BadRequest("Student payload is required.");
            }// Validate the incoming student object

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state when updating student with id = {Id}", id);
                return BadRequest(ModelState);
            }

            var existingstudent = studentservice.Get(id);
            if (existingstudent == null)
            {
                _logger.LogWarning("Student not found for update, id = {Id}", id);
                return NotFound($"Student with id = {id} was not found.");
            }

            studentservice.Update(id, student);
            _logger.LogInformation("Student with id = {Id} updated successfully", id);

            return NoContent();
        }

        // DELETE api/Student/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public ActionResult<Student> Delete(string id)
        {// Delete a student by ID
            _logger.LogInformation("Deleting student with id = {Id}", id);
            //  Validate the id format
            if (string.IsNullOrWhiteSpace(id) || !ObjectId.TryParse(id, out _))
            {
                _logger.LogWarning("Invalid student id format provided for delete: {Id}", id);
                return BadRequest("Invalid student id format.");
            }
            // Check if the student exists
            var student = studentservice.Get(id);
            if (student == null)
            {
                _logger.LogWarning("Student not found for delete, id = {Id}", id);
                return NotFound($"Student with id = {id} was not found.");
            }

            studentservice.Remove(student.Id);
            _logger.LogInformation("Student with id = {Id} deleted successfully", id);

            return Ok($"Student with id = {id} was deleted.");
        }
    }
}
