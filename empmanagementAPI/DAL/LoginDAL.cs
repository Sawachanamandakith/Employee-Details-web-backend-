//using System.Data.SqlClient;
//using Microsoft.Extensions.Configuration;
//using empmanagementAPI.Models;


//namespace empmanagementAPI.DAL
//{
//    public class LoginDAL
//    {
//        private readonly string _connectionString;

//        public LoginDAL(IConfiguration configuration)
//        {
//            _connectionString = configuration.GetConnectionString("DefaultConnection");
//        }

//        public bool ValidateUser(Login login)
//        {
//            using (SqlConnection con = new SqlConnection(_connectionString))
//            {
//                string query = "SELECT COUNT(*) FROM HR_User WHERE Username = @Username AND Password = @Password";
//                SqlCommand cmd = new SqlCommand(query, con);
//                cmd.Parameters.AddWithValue("@Username", login.Username);
//                cmd.Parameters.AddWithValue("@Password", login.Password);

//                con.Open();
//                int count = (int)cmd.ExecuteScalar();
//                return count > 0;
//            }
//        }
//    }
//}



using System.Data.SqlClient;
using empmanagementAPI.Models;
using Microsoft.Extensions.Configuration;


namespace empmanagementAPI.DAL
{
    public class LoginDAL
    {
        private readonly string _connectionString;

        public LoginDAL(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public bool ValidateUser(Login login)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "SELECT COUNT(*) FROM HR_User WHERE Username = @Username AND Password = @Password";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Username", login.Username);
                cmd.Parameters.AddWithValue("@Password", login.Password);

                con.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }
    }
}

