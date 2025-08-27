using empmanagementAPI.Models;
using empmanagementAPI.DAL;
using Microsoft.AspNetCore.Mvc;

namespace empmanagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HR_DivisionControllers : ControllerBase
    {
        private readonly HR_DivisionDAL hr_DivisionDAL;
            public HR_DivisionControllers(IConfiguration configuration)
        {
            string connectionString = configuration.GetConnectionString("DefaultConnection");
            hr_DivisionDAL = new HR_DivisionDAL(connectionString);
        }
        [HttpPost("AddDivision")]
        public IActionResult AddDivision(string id, string name, string status)
        {
            hr_DivisionDAL.AddDivision(id, name, status);
            return Ok("Division added successfully");
        }
        [HttpPut("UpdateDivision")]
        public IActionResult UpdateDivision(string id, string name, string status)
        {
            hr_DivisionDAL.UpdateDivision(id, name, status);
            return Ok("Division updated successfully");
        }
        [HttpDelete("DeleteDivision")]
        public IActionResult DeleteDivision(string id)
        {
            hr_DivisionDAL.DeleteDivision(id);
            return Ok("Division deleted successfully");
        }
        [HttpGet("GetAllDivisions")]
        public IActionResult GetAllDivisions()
        {
            var divisions = hr_DivisionDAL.GetAllDivisions();
            return Ok(divisions);
        }

    }
}
