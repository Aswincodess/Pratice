
using EFCRUD.Models;
using EFCRUD.Data;

namespace EFCRUD.Services
{
    public class DepartmentService : IDepartmentService
    {

        private readonly AppDbContext _context;

        public DepartmentService(AppDbContext context)
        {
            _context = context;
        }

        public void AddDepartment(Department department)
        {
            _context.Departments.Add(department);
            _context.SaveChanges();
        }
    }
}
