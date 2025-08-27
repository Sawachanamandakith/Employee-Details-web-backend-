using empmanagementAPI.DAL;
using Microsoft.AspNetCore.Mvc;

namespace empmanagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HR_HomeTownControllers : ControllerBase
    {
        private readonly HR_HomeTownDAL hr_HomeTownDAL;
        public HR_HomeTownControllers(IConfiguration configuration)
        {
            string connectionString = configuration.GetConnectionString("DefaultConnection");
            hr_HomeTownDAL = new HR_HomeTownDAL (connectionString);
        }

        [HttpPost("AddHomeTown")]
        public IActionResult AddHomeTown(string id, string city)
        {
            hr_HomeTownDAL.AddHomeTown(id, city);
            return Ok("HomeTown added successfully");
        }

        [HttpPut("UpdateHomeTown")]
        public IActionResult UpdateHomeTown(string id, string city)
        {
            hr_HomeTownDAL.UpdateHomeTown(id, city);
            return Ok("HomeTown updated successfully");
        }
        [HttpDelete("DeleteHomeTown")]
        public IActionResult DeleteHomeTown(string id)
        {
            hr_HomeTownDAL.DeleteHomeTown(id);
            return Ok("HomeTown deleted successfully");
        }
        [HttpGet("GetAllHomeTowns")]
        public IActionResult GetAllHomeTowns()
        {
            var hometowns = hr_HomeTownDAL.GetAllHomeTowns();
            return Ok(hometowns);
        }
    }
}
