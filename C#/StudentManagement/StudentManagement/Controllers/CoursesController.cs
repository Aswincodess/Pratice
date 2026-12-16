using Microsoft.AspNetCore.Mvc;
using StudentManagement.DTOs;
using StudentManagement.Interfaces;

namespace StudentManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _courseService;

        public CoursesController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        // GET ALL COURSES
        [HttpGet]
        public IActionResult GetAllCourses()
        {
            var courses = _courseService.GetAllCourses();
            return Ok(courses);
        }

        // GET COURSE BY ID
        [HttpGet("{id}")]
        public IActionResult GetCourseById(int id)
        {
            var course = _courseService.GetCourseById(id);

            if (course == null)
                return NotFound("Course not found");

            return Ok(course);
        }

        // CREATE COURSE
        [HttpPost]
        public IActionResult CreateCourse(CourseCreateDto dto)
        {
            _courseService.CreateCourse(dto);
            return Ok("Course created successfully");
        }

        // UPDATE COURSE
        [HttpPut("{id}")]
        public IActionResult UpdateCourse(int id, CourseCreateDto dto)
        {
            _courseService.UpdateCourse(id, dto);
            return Ok("Course updated successfully");
        }

        // DELETE COURSE
        [HttpDelete("{id}")]
        public IActionResult DeleteCourse(int id)
        {
            _courseService.DeleteCourse(id);
            return Ok("Course deleted successfully");
        }
    }
}