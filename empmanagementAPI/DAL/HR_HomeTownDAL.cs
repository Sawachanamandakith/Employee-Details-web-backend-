using System.Data.SqlClient;
using empmanagementAPI.Models;
namespace empmanagementAPI.DAL
{
    public class HR_HomeTownDAL
    {
        private readonly string _connectionString;
        public HR_HomeTownDAL(string connectionString)
        {
            _connectionString = connectionString;
        }
        public void AddHomeTown(string id, string City)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = @"INSERT INTO HR_HomeTown_Details (HR_hometown_id, HR_Current_city)
                                 VALUES (@id, @city)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@city", City);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void UpdateHomeTown(string id, string City)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = @"UPDATE HR_HomeTown_Details SET HR_Current_city=@city WHERE HR_hometown_id=@id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@city", City);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void DeleteHomeTown(string id)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "DELETE FROM HR_HomeTown_Details WHERE HR_hometown_id=@id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public List<HR_HomeTown_Details> GetAllHomeTowns()
        {
            List<HR_HomeTown_Details> hometowns = new List<HR_HomeTown_Details>();
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "SELECT HR_hometown_id, HR_Current_city FROM HR_HomeTown_Details";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        hometowns.Add(new HR_HomeTown_Details
                        {
                            HR_hometown_id = reader["HR_hometown_id"].ToString(),
                            HR_Current_city = reader["HR_Current_city"].ToString()
                        });
                    }
                }
            }
            return hometowns;
        }
    }
}
