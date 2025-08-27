//using empmanagementAPI.Models;
//using System.Data.SqlClient;
//using System.Collections.Generic;

//namespace empmanagementAPI.DAL
//{
//    public class HR_DepartmentDAL
//    {
//        private readonly string _connectionString;
//        public HR_DepartmentDAL(string connectionString)
//        {
//            _connectionString = connectionString;
//        }
//        public void AddDepartment(string id, string name, string status, string divisionid)
//        {
//            using (SqlConnection con = new SqlConnection(_connectionString))
//            {
//                string query = @"INSERT INTO HR_Department_Details 
//                                (HR_Department_id, HR_Department_name, HR_Department_Status, HR_Division_id)
//                                 VALUES (@id, @name, @status, @divisionid)";
//                SqlCommand cmd = new SqlCommand(query, con);
//                cmd.Parameters.AddWithValue("@id", id);
//                cmd.Parameters.AddWithValue("@name", name);
//                cmd.Parameters.AddWithValue("@status", status);
//                cmd.Parameters.AddWithValue("@divisionid", divisionid);
//                con.Open();
//                cmd.ExecuteNonQuery();
//            }
//        }
//        public void UpdateDepartment(string id, string name, string status, string divisionid)
//        {
//            using (SqlConnection con = new SqlConnection(_connectionString))
//            {
//                string query = @"UPDATE HR_Department_Details 
//                                (HR_Department_id, HR_Department_name, HR_Department_Status, HR_Division_id)
//                                 VALUES (@id, @name, @status, @divisionid)";
//                SqlCommand cmd = new SqlCommand(query, con);
//                cmd.Parameters.AddWithValue("@id", id);
//                cmd.Parameters.AddWithValue("@name", name);
//                cmd.Parameters.AddWithValue("@status", status);
//                cmd.Parameters.AddWithValue("@divisionid", divisionid);
//                con.Open();
//                cmd.ExecuteNonQuery();
//            }
//        }
//        public void DeleteDepartment(string id)
//        {
//            using (SqlConnection con = new SqlConnection(_connectionString))
//            {
//                string query = "DELETE FROM HR_Department_Details WHERE HR_Department_id=@id";
//                SqlCommand cmd = new SqlCommand(query, con);
//                cmd.Parameters.AddWithValue("@id", id);
//                con.Open();
//                cmd.ExecuteNonQuery();
//            }
//        }
//        public List<HR_Department_Details> GetAllDepartments()
//        {
//            List<HR_Department_Details> departments = new List<HR_Department_Details>();
//            using (SqlConnection con = new SqlConnection(_connectionString))
//            {
//                string query = "SELECT HR_Department_id, HR_Department_name, HR_Department_Status, HR_Division_id FROM HR_Department_Details";
//                SqlCommand cmd = new SqlCommand(query, con);
//                con.Open();
//                using (SqlDataReader reader = cmd.ExecuteReader())
//                {
//                    while (reader.Read())
//                    {
//                        departments.Add(new HR_Department_Details
//                        {
//                            HR_Department_id = reader["HR_Department_id"].ToString(),
//                            HR_Department_name = reader["HR_Department_name"].ToString(),
//                            HR_Department_Status = reader["HR_Department_Status"].ToString(),
//                            HR_Division_id = reader["HR_Division_id"].ToString()
//                        });
//                    }
//                }
//            }
//            return departments;
//        }
//    }
//}
using empmanagementAPI.Models;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace empmanagementAPI.DAL
{
    public class HR_DepartmentDAL
    {
        private readonly string _connectionString;

        public HR_DepartmentDAL(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void AddDepartment(string id, string name, string status, string divisionid)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = @"INSERT INTO HR_Department_Details 
                                (HR_Department_id, HR_Department_name, HR_Department_Status, HR_Division_id)
                                 VALUES (@id, @name, @status, @divisionid)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@divisionid", divisionid);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateDepartment(string id, string name, string status, string divisionid)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = @"UPDATE HR_Department_Details 
                                 SET HR_Department_name = @name,
                                     HR_Department_Status = @status,
                                     HR_Division_id = @divisionid
                                 WHERE HR_Department_id = @id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@divisionid", divisionid);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteDepartment(string id)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = "DELETE FROM HR_Department_Details WHERE HR_Department_id = @id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<HR_Department_Details> GetAllDepartments()
        {
            List<HR_Department_Details> departments = new List<HR_Department_Details>();

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                string query = @"SELECT HR_Department_id, HR_Department_name, 
                                        HR_Department_Status, HR_Division_id 
                                 FROM HR_Department_Details";

                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        departments.Add(new HR_Department_Details
                        {
                            HR_Department_id = reader["HR_Department_id"].ToString(),
                            HR_Department_name = reader["HR_Department_name"].ToString(),
                            HR_Department_Status = reader["HR_Department_Status"].ToString(),
                            HR_Division_id = reader["HR_Division_id"].ToString()
                        });
                    }
                }
            }

            return departments;
        }
    }
}
