using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace EFCRUD.Models
{
    public class Department
    {
        public int Id { get; set; }

        public string DepartmentName { get; set; }

        [ValidateNever]
        public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}