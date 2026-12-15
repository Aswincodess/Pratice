using EFDEMO.Models;

namespace EFDEMO.Services
{
    public interface IEmployeeService
    {

        List<Employee> GetAllEmployess();

        Employee GetById(int id);

        Employee Create(Employee employee);

        Employee Update(int id, Employee employee);

        bool Delete(int id);
    }
}
