using StudentManagement.DTOs;

namespace StudentManagement.Interfaces
{
    public interface ICourseService
    {
        List<CourseResponseDto> GetAllCourses();

        CourseResponseDto GetCourseById(int id);

        void CreateCourse(CourseCreateDto dto);

        void UpdateCourse(int id, CourseCreateDto dto);

        void DeleteCourse(int id);
    }
}