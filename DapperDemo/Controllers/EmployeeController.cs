using DapperDemo.Data.Repository;
using DapperDemo.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DapperDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly EmployeeRepository _employeeRepository;

        public EmployeeController(EmployeeRepository employeeRepo)
        {
            _employeeRepository = employeeRepo ??
                throw new ArgumentNullException(nameof(employeeRepo), "Employee repository cannot be null.");
        }

        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            try
            {
                var employees = await _employeeRepository.GetAllEmployeesAsync();
                return Ok(employees);
            }
            catch (Exception ex)
            {
                // Log the exception (not implemented here)
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "An error occurred while retrieving employees: " + ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            try
            {
                var employee = await _employeeRepository.GetEmployeeByIdAsync(id);
                if (employee == null)
                {
                    return NotFound($"Employee with ID {id} not found.");
                }
                return Ok(employee);
            }
            catch (Exception ex)
            {
                // Log the exception (not implemented here)
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "An error occurred while retrieving the employee: " + ex.Message);
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddEmployee([FromBody] Employees employee)
        {
            if (employee == null)
            {
                return BadRequest("Employee data is null.");
            }
            try
            {
                var newEmployeeId = await _employeeRepository.Add(employee);
                return CreatedAtAction(nameof(GetEmployeeById), new { id = newEmployeeId }, employee);
            }
            catch (Exception ex)
            {
                // Log the exception (not implemented here)
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "An error occurred while adding the employee: " + ex.Message);
            }
        }

        [HttpPut]
        public async Task<IActionResult> UpdateEmployee([FromBody] Employees employee)
        {
            if (employee == null || employee.ID <= 0)
            {
                return BadRequest("Invalid employee data.");
            }
            try
            {
                var rowsAffected = await _employeeRepository.Update(employee);
                if (rowsAffected == 0)
                {
                    return NotFound($"Employee with ID {employee.ID} not found.");
                }
                return NoContent(); // 204 No Content
            }
            catch (Exception ex)
            {
                // Log the exception (not implemented here)
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "An error occurred while updating the employee: " + ex.Message);
            }
        }

        [HttpGet("details")]
        public async Task<IActionResult> GetEmployeeDetails()
        {
            try
            {
                var employeeDetails = await _employeeRepository.GetEmployeeDetails();
                return Ok(employeeDetails);
            }
            catch (Exception ex)
            {
                // Log the exception (not implemented here)
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "An error occurred while retrieving employee details: " + ex.Message);
            }
        }

        [HttpPost("add-with-department-update")]
        public async Task<IActionResult> AddEmployeeWithDepartment([FromBody] Employees employees, string department)
        {
            if (employees == null)
            {
                return NotFound("Employees data is null.");
            }

            try
            {
                var success = await _employeeRepository.AddEmployeeAndUpdateDepartment(employees, department);

                if (success)
                {
                    return Ok("Employee added and department updated successfully.");
                }
                else
                {
                    return StatusCode(StatusCodes.Status500InternalServerError, "Transaction failed.");
                }
            }
            catch (Exception ex)
            {
                // log ex if needed
                return StatusCode(StatusCodes.Status500InternalServerError, "Error: " + ex.Message);
            }
        }

        [HttpGet("by-department/{deptId}")]
        public async Task<IActionResult> GetEmployeesByDepartment(int deptId)
        {
            try
            {
                var employees = await _employeeRepository.GetEmployeesByDepartment(deptId);
                if (employees == null || !employees.Any())
                {
                    return NotFound($"No employees found for department ID {deptId}.");
                }
                return Ok(employees);
            }
            catch (Exception ex)
            {
                // Log the exception (not implemented here)
                return StatusCode(StatusCodes.Status500InternalServerError,
                    "An error occurred while retrieving employees by department: " + ex.Message);
            }
        }

    }
}
