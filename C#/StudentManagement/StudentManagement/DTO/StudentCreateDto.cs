namespace StudentManagement.DTOs
{
    public class StudentCreateDto
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public DateTime DOB { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Password { get; set; }
        public int CourseId { get; set; }
    }
}