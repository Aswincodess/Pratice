
using AutoMapper;
using StudentManagement.Data;
using StudentManagement.DTOs;
using StudentManagement.Interfaces;
using StudentManagement.Models;

namespace StudentManagement.Services
{
    public class StudentService : IStudentService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public StudentService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // GET ALL STUDENTS
        public List<StudentResponseDto> GetAllStudents()
        {
            var students = _context.Students.ToList();

            return _mapper.Map<List<StudentResponseDto>>(students);
        }

        // GET STUDENT BY ID
        public StudentResponseDto GetStudentById(int id)
        {
            var student = _context.Students.Find(id);

            if (student == null)
                return null;

            return _mapper.Map<StudentResponseDto>(student);
        }

        public void CreateStudent(StudentCreateDto dto)
        {
            var student = _mapper.Map<Student>(dto);

            student.PasswordHash =
                BCrypt.Net.BCrypt.HashPassword(dto.Password);

            _context.Students.Add(student);

            try
            {
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.InnerException?.Message ?? ex.Message);
                throw;
            }
        }

        // UPDATE STUDENT
        public void UpdateStudent(int id, StudentUpdateDto dto)
        {
            var student = _context.Students.Find(id);

            if (student == null)
                return;

            _mapper.Map(dto, student);

            _context.SaveChanges();
        }

        // DELETE STUDENT
        public void DeleteStudent(int id)
        {
            var student = _context.Students.Find(id);

            if (student == null)
                return;

            _context.Students.Remove(student);
            _context.SaveChanges();
        }


        //pagination

        // PAGINATION
        public List<StudentResponseDto> GetStudentsPaged(int pageNumber, int pageSize)
        {
            var students = _context.Students
                .OrderBy(s => s.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return _mapper.Map<List<StudentResponseDto>>(students);
        }
    }
}
