using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ADOCRUD.Models;

namespace ADOCRUD.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {

        [HttpPost]

        public IActionResult InsertStudent(Student student)
        {
            int resukt
        }
    }
}
