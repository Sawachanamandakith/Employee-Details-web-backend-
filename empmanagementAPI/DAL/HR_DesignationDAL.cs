using empmanagementAPI.Models;
using System.Data.SqlClient;
namespace empmanagementAPI.DAL
{
    public class HR_DesignationDAL
    {
        private readonly string _connectionString;
        public HR_DesignationDAL(string connectionString)
        {
            _connectionString = connectionString;
        }
        public void AddDesignation(string id, string details, string status)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = @"INSERT INTO HR_Designation_Details (HR_Designation_id, HR_Designation_datails, HR_Desigination_status)
                                 VALUES (@id, @details, @status)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@details", details);
                cmd.Parameters.AddWithValue("@status", status);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void UpdateDesignation(string id, string details, string status)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = @"UPDATE HR_Designation_Details SET HR_Designation_datails=@details, HR_Desigination_status=@status
                                 WHERE HR_Designation_id=@id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@details", details);
                cmd.Parameters.AddWithValue("@status", status);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void DeleteDesignation(string id)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "DELETE FROM HR_Designation_Details WHERE HR_Designation_id=@id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public List<HR_Designation_Details> GetAllDesignations()
        {
            List<HR_Designation_Details> designations = new List<HR_Designation_Details>();
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "SELECT HR_Designation_id, HR_Designation_datails, HR_Desigination_status FROM HR_Designation_Details";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        designations.Add(new HR_Designation_Details
                        {
                            HR_Designation_id = reader["HR_Designation_id"].ToString(),
                            HR_Designation_details = reader["HR_Designation_datails"].ToString(),
                            HR_Designation_status = reader["HR_Desigination_status"].ToString()
                        });
                    }
                }
            }
            return designations;
        }
    }
}
