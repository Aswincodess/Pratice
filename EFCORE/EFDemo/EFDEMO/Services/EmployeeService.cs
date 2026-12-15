using EFDEMO.Data;
using EFDEMO.Models;
using EFDEMO.Data;
using EFDEMO.Models;
using EFDEMO.Services;

namespace EFCoreCRUD.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly AppDbContext _context;

        public EmployeeService(AppDbContext context)
        {
            _context = context;
        }

        // GET ALL
        public List<Employee> GetAll()
        {
            return _context.Employees.ToList();
        }

        // GET BY ID
        public Employee GetById(int id)
        {
            return _context.Employees.Find(id);
        }

        // CREATE
        public Employee Create(Employee employee)
        {
            _context.Employees.Add(employee);
            _context.SaveChanges();

            return employee;
        }

        // UPDATE
        public Employee Update(int id, Employee employee)
        {
            var existing = _context.Employees.Find(id);

            if (existing == null)
                return null;

            existing.Name = employee.Name;
            existing.Salary = employee.Salary;
            existing.JoiningDate = employee.JoiningDate;

            _context.SaveChanges();

            return existing;
        }

        // DELETE
        public bool Delete(int id)
        {
            var employee = _context.Employees.Find(id);

            if (employee == null)
                return false;

            _context.Employees.Remove(employee);
            _context.SaveChanges();

            return true;
        }
    }
}