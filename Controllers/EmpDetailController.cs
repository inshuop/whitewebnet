using Microsoft.AspNetCore.Mvc;
using Whiteweb6.Models;

namespace Whiteweb6.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmpDetailController : ControllerBase
    {
        // In-memory list to simulate database
        private static List<EmpDetail> _employees = new List<EmpDetail>
{
    new EmpDetail { EmpId = 1, EmpCode = "E001", Position = "Developer" },
    new EmpDetail { EmpId = 2, EmpCode = "E002", Position = "Manager" }
};


        // GET: api/empdetail
        [HttpGet]
        public IActionResult GetEmployees()
        {
            return Ok(_employees);
        }

        // GET: api/empdetail/5
        [HttpGet("{id}")]
        public IActionResult GetEmployee(int id)
        {
            var employee = _employees.FirstOrDefault(e => e.EmpId == id);
            if (employee == null) return NotFound();
            return Ok(employee);
        }

        // POST: api/empdetail
        [HttpPost]
        public IActionResult CreateEmployee([FromBody] EmpDetail emp)
        {
            if (emp == null)
                return BadRequest("Employee data is required");

            // Generate a new ID
            emp.EmpId = _employees.Max(e => e.EmpId) + 1;
            _employees.Add(emp);

            return CreatedAtAction(nameof(GetEmployee), new { id = emp.EmpId }, emp);
        }
    }
}
