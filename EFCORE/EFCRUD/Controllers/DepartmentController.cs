using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EFCRUD.Models;
using EFCRUD.Services;
using Microsoft.AspNetCore.Mvc;


namespace EFCRUD.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IDepartmentService _departmentService;

        public DepartmentController(IDepartmentService departmentService)
        {
            _departmentService

                = departmentService;


        }
        [HttpPost]
        public IActionResult AddDepartment(Department department)
        {
            _departmentService.AddDepartment(department);
            return Ok("added successfully");
        }
    }
}
