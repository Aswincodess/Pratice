
using Microsoft.AspNetCore.Mvc;
using StudentManagement.DTOs;
using StudentManagement.Interfaces;

namespace StudentManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        // GET: api/students
        [HttpGet]
        public IActionResult GetAllStudents()
        {
            var students = _studentService.GetAllStudents();

            return Ok(students);
        }

        // GET: api/students/5
        [HttpGet("{id}")]
        public IActionResult GetStudentById(int id)
        {
            var student = _studentService.GetStudentById(id);

            if (student == null)
                return NotFound("Student not found");

            return Ok(student);
        }

        // POST: api/students
        [HttpPost]
        public IActionResult CreateStudent(StudentCreateDto dto)
        {
            _studentService.CreateStudent(dto);

            return Ok("Student created successfully");
        }

        // PUT: api/students/5
        [HttpPut("{id}")]
        public IActionResult UpdateStudent(int id, StudentUpdateDto dto)
        {
            _studentService.UpdateStudent(id, dto);

            return Ok("Student updated successfully");
        }

        // DELETE: api/students/5
        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            _studentService.DeleteStudent(id);

            return Ok("Student deleted successfully");
        }

        // PAGINATION
        [HttpGet("paginated")]
        public IActionResult GetStudentsPaged(int pageNumber = 1, int pageSize = 5)
        {
            if (pageNumber < 1 || pageSize < 1)
                return BadRequest("Page number and page size must be greater than 0");

            var students = _studentService.GetStudentsPaged(pageNumber, pageSize);

            return Ok(students);
        }
    }
}
