using StudentManagement.Data;
using StudentManagement.DTOs;
using StudentManagement.Interfaces;
using StudentManagement.Models;

namespace StudentManagement.Services
{
    public class CourseService : ICourseService
    {
        private readonly AppDbContext _context;

        public CourseService(AppDbContext context)
        {
            _context = context;
        }

        // GET ALL COURSES
        public List<CourseResponseDto> GetAllCourses()
        {
            return _context.Courses
                .Select(c => new CourseResponseDto
                {
                    Id = c.Id,
                    CourseName = c.CourseName,
                    Duration = c.Duration
                })
                .ToList();
        }

        // GET COURSE BY ID
        public CourseResponseDto GetCourseById(int id)
        {
            var course = _context.Courses.Find(id);

            if (course == null)
                return null;

            return new CourseResponseDto
            {
                Id = course.Id,
                CourseName = course.CourseName,
                Duration = course.Duration
            };
        }

        // CREATE COURSE
        public void CreateCourse(CourseCreateDto dto)
        {
            var course = new Course
            {
                CourseName = dto.CourseName,
                Duration = dto.Duration
            };

            _context.Courses.Add(course);
            _context.SaveChanges();
        }

        // UPDATE COURSE
        public void UpdateCourse(int id, CourseCreateDto dto)
        {
            var course = _context.Courses.Find(id);

            if (course == null)
                return;

            course.CourseName = dto.CourseName;
            course.Duration = dto.Duration;

            _context.SaveChanges();
        }

        // DELETE COURSE
        public void DeleteCourse(int id)
        {
            var course = _context.Courses.Find(id);

            if (course == null)
                return;

            _context.Courses.Remove(course);
            _context.SaveChanges();
        }
    }
}