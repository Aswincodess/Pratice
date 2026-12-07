using EFCRUD.Models;

namespace EFCRUD.Services
{
    public interface IEmployeeService
    {

        List<Employee> GetAllEmployees();

        Employee GetEmployeeById(int id);

        void AddEmployee(Employee employee);

        void UpdateEmployee(Employee employee);

        void DeleteEmployee(int id);


    }
}
