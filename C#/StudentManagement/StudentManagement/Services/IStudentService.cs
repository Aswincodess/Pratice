using StudentManagement.DTOs;

namespace StudentManagement.Interfaces
{
    public interface IStudentService
    {
        List<StudentResponseDto> GetAllStudents();

        StudentResponseDto GetStudentById(int id);

        void CreateStudent(StudentCreateDto dto);

        void UpdateStudent(int id, StudentUpdateDto dto);

        void DeleteStudent(int id);

        List<StudentResponseDto> GetStudentsPaged(int pageNumber, int pageSize);
    }
}