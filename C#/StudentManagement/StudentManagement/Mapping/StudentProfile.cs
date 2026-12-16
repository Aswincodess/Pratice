using AutoMapper;
using StudentManagement.Models;
using StudentManagement.DTOs;

namespace StudentManagement.Mapping
{
    public class StudentProfile : Profile
    {
        public StudentProfile()
        {
            CreateMap<Student, StudentResponseDto>();

            CreateMap<StudentCreateDto, Student>()
                .ForMember(dest => dest.PasswordHash,
                    opt => opt.Ignore());

            CreateMap<StudentUpdateDto, Student>();
        }
    }
}