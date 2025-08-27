using empmanagementAPI.Models;
using System.Data.SqlClient;
using System.Data;

namespace empmanagementAPI.DAL
{
    public class HR_DivisionDAL
    {
        private readonly string _connectionString;
        public HR_DivisionDAL(string connectionString)
        {
            _connectionString = connectionString;
        }
        public void AddDivision(string id, string name, string status)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = @"INSERT INTO HR_Division_Details (HR_Division_id, HR_Division_name, HR_Division_status)
                                 VALUES (@id, @name, @status)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@status", status);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void UpdateDivision(string id,string name,string status)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = @"UPDATE HR_Division_Details SET HR_Division_name=@name, HR_Division_status=@status
                                 WHERE HR_Division_id=@id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@status", status);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void DeleteDivision(string id)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "DELETE FROM HR_Division_Details WHERE HR_Division_id=@id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public List<HR_Division_Details> GetAllDivisions()
        {
            List<HR_Division_Details> divisions = new List<HR_Division_Details>();
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "SELECT HR_Division_id, HR_Division_name, HR_Division_status FROM HR_Division_Details";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        divisions.Add(new HR_Division_Details
                        {
                            HR_Division_id = reader["HR_Division_id"].ToString(),
                            HR_Division_name = reader["HR_Division_name"].ToString(),
                            HR_Division_status = reader["HR_Division_status"].ToString()
                        });
                    }
                }
            }
            return divisions;
        }
    }
}
