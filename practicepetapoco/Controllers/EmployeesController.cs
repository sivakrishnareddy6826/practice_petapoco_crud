using Microsoft.AspNetCore.Mvc;
using practicepetapoco.Entities;
using practicepetapoco.Repository.Interface;

namespace practicepetapoco.Controllers
{
    [ApiController]
    [Route("api/employees")]
    public class EmployeesController : ControllerBase
    {
        private readonly IEmployeeRepository _employeeRepo;

        public EmployeesController(IEmployeeRepository employeeRepo)
        {
            _employeeRepo = employeeRepo;
        }

        [HttpGet]
        public async Task<IActionResult> Get(
            int pageNumber = 1,
            int pageSize = 10,
            string search = "",
            string sortBy = "EmployeeId",
            string sortDirection = "asc")
        {
            var result = await _employeeRepo.GetPagedAsync(
                pageNumber, pageSize, search, sortBy, sortDirection);

            return Ok(new
            {
                result.Items,
                result.TotalItems,
                result.TotalPages,
                result.CurrentPage
            });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var employee = await _employeeRepo.GetByIdAsync(id);
            return employee == null ? NotFound() : Ok(employee);
        }
        [HttpGet("employeeansDept/{id}")]
        public async Task<IActionResult> GetEmployeeAndDeptByEmpId(int id)
        {
            var result = await _employeeRepo.GetEmployeeWithDepartmentAsync(id);
            return result == null ? NotFound() : Ok(result);
        }
        [HttpGet("all-empployees")]
        public async Task<IActionResult> GetAllEmployees()
        {
            var employee = await _employeeRepo.GetAllEmployees();
            return employee == null ? NotFound() : Ok(employee);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Employee employee)
        {
            var id = await _employeeRepo.CreateAsync(employee);
            return CreatedAtAction(nameof(GetById), new { id }, employee);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Employee employee)
        {
            employee.EmployeeId = id;
            var updated = await _employeeRepo.UpdateAsync(employee);
            return updated ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _employeeRepo.DeleteAsync(id);
            return deleted ? NoContent() : NotFound();
        }
    }

}
