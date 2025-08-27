using empmanagementAPI.DAL;
using Microsoft.AspNetCore.Mvc;

namespace empmanagementAPI.Controllers
{

        [ApiController]
        [Route("api/[controller]")]
        public class HR_DepartmentController: ControllerBase
        {
            private readonly HR_DepartmentDAL hr_DepartmentDAL;
            public HR_DepartmentController(IConfiguration configuration)
            {
                string connectionString = configuration.GetConnectionString("DefaultConnection");
                hr_DepartmentDAL = new HR_DepartmentDAL(connectionString);
            }

        [HttpPost("AddDepartment")]
        public IActionResult AddDepartment(string id, string name, string status, string divisionid)
        {
            hr_DepartmentDAL.AddDepartment(id, name, status, divisionid);
            return Ok("Department added successfully");
        }

        [HttpPut("UpdateDepartment")]
        public IActionResult UpdateDepartment(string id, string name, string status, string divisionid)
        {
            hr_DepartmentDAL.UpdateDepartment(id, name, status, divisionid);
            return Ok("Department updated successfully");
        }

        [HttpDelete("DeleteDepartment")]
        public IActionResult DeleteDepartment(string id)
        {
            hr_DepartmentDAL.DeleteDepartment(id);
            return Ok("Department deleted successfully");
        }
        [HttpGet("GetAllDepartments")]
        public IActionResult GetAllDepartments()
        {
            var departments = hr_DepartmentDAL.GetAllDepartments();
            return Ok(departments);
        }

    }
}
