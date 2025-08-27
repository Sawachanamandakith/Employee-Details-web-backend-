using empmanagementAPI.DAL;
using Microsoft.AspNetCore.Mvc;

namespace empmanagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HR_EducationControllers : ControllerBase
    {
        private readonly HR_EducationDAL hr_EducationDAL;
        public HR_EducationControllers(IConfiguration configuration)
        {
            string connectionString = configuration.GetConnectionString("DefaultConnection");
            hr_EducationDAL = new HR_EducationDAL(connectionString);
        }

        [HttpPost("AddEducation")]
        public IActionResult AddEducation(string id, string institution)
        {
            hr_EducationDAL.AddEducation(id, institution);
            return Ok("Education added successfully");
        }

        [HttpPut("UpdateEducation")]
        public IActionResult UpdateEducation(string id, string institution)
        {
            hr_EducationDAL.UpdateEducation(id, institution);
            return Ok("Education updated successfully");
        }

        [HttpDelete("DeleteEducation")]
        public IActionResult DeleteEducation(string id)
        {
            hr_EducationDAL.DeleteEducation(id);
            return Ok("Education deleted successfully");
        }
        [HttpGet("GetAllEducations")]
        public IActionResult GetAllEducations()
        {
            var educations = hr_EducationDAL.GetAllEducations();
            return Ok(educations);
        }

    }
}
