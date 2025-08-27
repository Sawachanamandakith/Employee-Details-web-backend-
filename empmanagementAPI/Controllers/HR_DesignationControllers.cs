using empmanagementAPI.DAL;
using Microsoft.AspNetCore.Mvc;

namespace empmanagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HR_DesignationControllers : ControllerBase
    {
        private readonly HR_DesignationDAL hr_DesignationDAL;
        public HR_DesignationControllers(IConfiguration configuration)
        {
            string connectionString = configuration.GetConnectionString("DefaultConnection");
            hr_DesignationDAL = new HR_DesignationDAL(connectionString);
        }

        [HttpPost("AddDesignation")]
        public IActionResult AddDesignation(string id, string details, string status)
        {
            hr_DesignationDAL.AddDesignation(id, details, status);
            return Ok("Designation added successfully");
        }

        [HttpPut("UpdateDesignation")]
        public IActionResult UpdateDesignation(string id, string details, string status)
        {
            hr_DesignationDAL.UpdateDesignation(id, details, status);
            return Ok("Designation updated successfully");
        }

        [HttpDelete("DeleteDesignation")]
        public IActionResult DeleteDesignation(string id)
        {
            hr_DesignationDAL.DeleteDesignation(id);
            return Ok("Designation deleted successfully");
        }
        [HttpGet("GetAllDesignations")]
        public IActionResult GetAllDesignations()
        {
            var designations = hr_DesignationDAL.GetAllDesignations();
            return Ok(designations);
        }

    }
}
