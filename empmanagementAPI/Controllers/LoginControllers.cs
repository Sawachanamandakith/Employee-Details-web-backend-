//using Microsoft.AspNetCore.Mvc;
//using empmanagementAPI.Models;
//using empmanagementAPI.DAL;



//namespace empmanagementAPI.Controllers
//{

//    //public class LoginControllers
//    [ApiController]
//    [Route("api/[controller]")]
//    public class LoginControllers : ControllerBase
//    {
//        private readonly LoginDAL _loginDAL;

//        public LoginControllers(IConfiguration configuration)
//        {
//            _loginDAL = new LoginDAL(configuration);
//        }

//        [HttpPost]
//        public IActionResult Login([FromBody] Login login)
//        {
//            if (_loginDAL.ValidateUser(login))
//            {
//                return Ok("Login successful");
//            }
//            else
//            {
//                return Unauthorized("Invalid username or password");
//            }
//        }
//    }
//}


using empmanagementAPI.DAL;
using empmanagementAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;


namespace empmanagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoginControllers : ControllerBase
    {
        private readonly LoginDAL _loginDAL;
        private readonly IConfiguration _configuration;

        public LoginControllers(IConfiguration configuration)
        {
            _loginDAL = new LoginDAL(configuration);
            _configuration = configuration;
        }

        [HttpPost]
        public IActionResult Login([FromBody] Login login)
        {
            if (_loginDAL.ValidateUser(login))
            {
                var token = GenerateJwtToken(login.Username);
                return Ok(new { Token = token });
            }

            return Unauthorized("Invalid username or password");
        }

        private string GenerateJwtToken(string username)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}

