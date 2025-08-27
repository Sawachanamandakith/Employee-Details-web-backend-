using empmanagementAPI.Models;
using System.Data.SqlClient;

namespace empmanagementAPI.DAL
{
    public class HR_LocationDAL
    {
        private readonly string _connectionString;
        public HR_LocationDAL(string connectionString)
        {
            _connectionString = connectionString;
        }
        public void AddLocation(string id,string name,string status,string divisionid,string departmentid)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = @"INSERT INTO HR_Location_Details 
                                (HR_Location_id, HR_Location_name, HR_Location_status, HR_Division_id, HR_Department_id)
                                 VALUES (@id, @name, @status, @divisionId, @departmentId)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@divisionid", divisionid);
                cmd.Parameters.AddWithValue("@departmentid", departmentid);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void UpdateLocation(string id, string name, string status, string divisionid, string departmentid)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = @"UPDATE HR_Location_Details SET 
                                HR_Location_name=@name, HR_Location_status=@status, HR_Division_id=@divisionId, HR_Department_id=@departmentId
                                WHERE HR_Location_id=@id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@divisionid", divisionid);
                cmd.Parameters.AddWithValue("@departmentid", departmentid);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public void DeleteLocation(string id)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "DELETE FROM HR_Location_Details WHERE HR_Location_id=@id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public List<HR_Location_Details> GetAllLocations()
        {
            List<HR_Location_Details> locations = new List<HR_Location_Details>();
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "SELECT HR_Location_id, HR_Location_name, HR_Location_status, HR_Division_id, HR_Department_id FROM HR_Location_Details";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        locations.Add(new HR_Location_Details
                        {
                            HR_Location_id = reader["HR_Location_id"].ToString(),
                            HR_Location_name = reader["HR_Location_name"].ToString(),
                            HR_Location_status = reader["HR_Location_status"].ToString(),
                            HR_Division_id = reader["HR_Division_id"].ToString(),
                            HR_Department_id = reader["HR_Department_id"].ToString()
                        });
                    }
                }
            }
            return locations;
        }
    }
}
