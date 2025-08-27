using empmanagementAPI.DAL;
using Microsoft.AspNetCore.Mvc;

namespace empmanagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HR_LocationControllers : ControllerBase
    {
        private readonly HR_LocationDAL hr_LocationDAL;
        public HR_LocationControllers(IConfiguration configuration)
        {
            string connectionString = configuration.GetConnectionString("DefaultConnection");
            hr_LocationDAL = new HR_LocationDAL(connectionString);
        }
        [HttpPost("AddLocation")]
        public IActionResult AddLocation(string id, string name, string status, string divisionid, string departmentid)
        {
            hr_LocationDAL.AddLocation(id, name, status, divisionid, departmentid);
            return Ok("Location added successfully");
        }
        [HttpPut("UpdateLocation")]
        public IActionResult UpdateLocation(string id, string name, string status, string divisionid, string departmentid)
        {
            hr_LocationDAL.UpdateLocation(id, name, status, divisionid, departmentid);
            return Ok("Location updated successfully");
        }
        [HttpDelete("DeleteLocation")]
        public IActionResult DeleteLocation(string id)
        {
            hr_LocationDAL.DeleteLocation(id);
            return Ok("Location deleted successfully");
        }
        [HttpGet("GetAllLocations")]
        public IActionResult GetAllLocations()
        {
            var locations = hr_LocationDAL.GetAllLocations();
            return Ok(locations);
        }
    }
}
