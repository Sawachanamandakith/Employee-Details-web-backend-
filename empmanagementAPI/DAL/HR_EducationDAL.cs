using empmanagementAPI.Models;
using System.Data.SqlClient;
namespace empmanagementAPI.DAL
{
    public class HR_EducationDAL
    {
        private readonly string _connectionString;
        public HR_EducationDAL(string connectionString)
        {
            _connectionString = connectionString;
        }
        public void AddEducation(string id, string institution)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = @"INSERT INTO HR_Education_Details (HR_Edu_id, HR_Institution_details)
                                 VALUES (@id, @institution)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@institution", institution);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void UpdateEducation(string id, string institution)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = @"UPDATE HR_Education_Details SET HR_Institution_details=@institution WHERE HR_Edu_id=@id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@institution", institution);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void DeleteEducation(string id)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "DELETE FROM HR_Education_Details WHERE HR_Edu_id=@id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public List<HR_Education_Details> GetAllEducations()
        {
            List<HR_Education_Details> educations = new List<HR_Education_Details>();
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "SELECT HR_Edu_id, HR_Institution_details FROM HR_Education_Details";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        educations.Add(new HR_Education_Details
                        {
                            HR_Edu_id = reader["HR_Edu_id"].ToString(),
                            HR_Institution_details = reader["HR_Institution_details"].ToString()
                       
                        });
                    }
                }
            }
            return educations;
        }
    }
}
