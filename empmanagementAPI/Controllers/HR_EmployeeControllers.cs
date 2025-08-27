using empmanagementAPI.DAL;
using empmanagementAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;

namespace empmanagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HR_EmployeeControllers : ControllerBase
    {
        private readonly HR_EmployeeDAL hr_EmployeeDAL;
        public HR_EmployeeControllers(IConfiguration configuration)
        {
            string connectionString = configuration.GetConnectionString("DefaultConnection");
            hr_EmployeeDAL = new HR_EmployeeDAL(connectionString);
        }
        [HttpPost("AddEmployee")]
        public IActionResult AddEmployee(HR_Employee_Details emp)
        {
            hr_EmployeeDAL.AddEmployee(emp);
            return Ok("Employee added successfully");
        }

        [HttpPut("UpdateEmployee")]
        public IActionResult UpdateEmployee(HR_Employee_Details emp)
        {
            hr_EmployeeDAL.UpdateEmployee(emp);
            return Ok("Employee updated successfully");
        }
        
        [HttpDelete("DeleteEmployee")]
        public IActionResult DeleteEmployee(string id)
        {
            hr_EmployeeDAL.DeleteEmployee(id);
            return Ok("Employee deleted successfully");
        }
        [HttpGet("GetAllEmployees")]
        public IActionResult GetAllEmployees()
        {
            var employees = hr_EmployeeDAL.GetAllEmployees();
            return Ok(employees);
        }


    }
}
