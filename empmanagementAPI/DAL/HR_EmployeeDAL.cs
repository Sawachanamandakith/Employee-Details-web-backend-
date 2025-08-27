
using empmanagementAPI.Models;
using System.Data.SqlClient;

namespace empmanagementAPI.DAL
{
    public class HR_EmployeeDAL
    {
        private readonly string _connectionString;
        public HR_EmployeeDAL(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void AddEmployee(HR_Employee_Details emp)
        {
           
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
               con.Open();
                string query = @"INSERT INTO HR_Employee_Details
                    (HR_Emp_id, HR_Emp_DOB, HR_Emp_Gender, HR_Emp_Status, HR_Emp_NameWithInitials, 
                     HR_Emp_fullName, HR_Emp_AddressL1, HR_Emp_AddressL2, HR_Emp_AddressL3,
                     HR_EMP_updateBy, HR_EMP_updateDate, HR_EMP_createBy, HR_EMP_createDate, 
                     hR_Location_id, hR_Division_id, hR_Department_id, hR_hometown_id, 
                     HR_Edu_name, HR_Designation_id)
                    VALUES
                    (@HR_Emp_id, @HR_Emp_DOB, @HR_Emp_Gender, @HR_Emp_Status, @HR_Emp_NameWithInitials, 
                     @HR_Emp_fullName, @HR_Emp_AddressL1, @HR_Emp_AddressL2, @HR_Emp_AddressL3,
                     @HR_EMP_updateBy, @HR_EMP_updateDate, @HR_EMP_createBy, @HR_EMP_createDate, 
                     @HR_Location_id, @HR_Division_id, @HR_Department_id, @HR_hometown_id, 
                     @HR_Edu_name, @HR_Designation_id)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@HR_Emp_id", emp.HR_Emp_id);
                cmd.Parameters.AddWithValue("@HR_Emp_DOB", emp.HR_Emp_DOB);
                cmd.Parameters.AddWithValue("@HR_Emp_Gender", emp.HR_Emp_Gender);
                cmd.Parameters.AddWithValue("@HR_Emp_Status", emp.HR_Emp_Status);
                cmd.Parameters.AddWithValue("@HR_Emp_NameWithInitials", emp.HR_Emp_NameWithInitials);
                cmd.Parameters.AddWithValue("@HR_Emp_fullName", emp.HR_Emp_fullName ?? "");
                cmd.Parameters.AddWithValue("@HR_Emp_AddressL1", emp.HR_Emp_AddressL1);
                cmd.Parameters.AddWithValue("@HR_Emp_AddressL2", emp.HR_Emp_AddressL2 ?? "");
                cmd.Parameters.AddWithValue("@HR_Emp_AddressL3", emp.HR_Emp_AddressL3 ?? "");
                cmd.Parameters.AddWithValue("@HR_EMP_updateBy", emp.HR_EMP_updateBy ?? "");
                cmd.Parameters.AddWithValue("@HR_EMP_updateDate", emp.HR_EMP_updateDate ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@HR_EMP_createBy", emp.HR_EMP_createBy ?? "");
                cmd.Parameters.AddWithValue("@HR_EMP_createDate", emp.HR_EMP_createDate ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@HR_Location_id", emp.HR_Location_id ?? "");
                cmd.Parameters.AddWithValue("@HR_Division_id", emp.HR_Division_id ?? "");
                cmd.Parameters.AddWithValue("@HR_Department_id", emp.HR_Department_id ?? "");
                cmd.Parameters.AddWithValue("@HR_hometown_id", emp.HR_hometown_id ?? "");
                cmd.Parameters.AddWithValue("@HR_Edu_name", emp.HR_Edu_name ?? "");
                cmd.Parameters.AddWithValue("@HR_Designation_id", emp.HR_Designation_id?? "");

              
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateEmployee(HR_Employee_Details emp)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();
                string query = @"UPDATE HR_Employee_Details SET 
                    HR_Emp_DOB=@HR_Emp_DOB, HR_Emp_Gender=@HR_Emp_Gender, HR_Emp_Status=@HR_Emp_Status,
                    HR_Emp_NameWithInitials=@HR_Emp_NameWithInitials, HR_Emp_fullName=@HR_Emp_fullName,
                    HR_Emp_AddressL1=@HR_Emp_AddressL1, HR_Emp_AddressL2=@HR_Emp_AddressL2, HR_Emp_AddressL3=@HR_Emp_AddressL3,
                    HR_EMP_updateBy=@HR_EMP_updateBy, HR_EMP_updateDate=@HR_EMP_updateDate,
                    HR_EMP_createBy=@HR_EMP_createBy, HR_EMP_createDate=@HR_EMP_createDate,
                    HR_Location_id=@HR_Location_id, HR_Division_id=@HR_Division_id,
                    HR_Department_id=@HR_Department_id, HR_hometown_id=@HR_hometown_id,
                    HR_Edu_id=@HR_Edu_id, HR_Designation_id=@HR_Designation_id
                    WHERE HR_Emp_id=@HR_Emp_id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@HR_Emp_id", emp.HR_Emp_id);
                cmd.Parameters.AddWithValue("@HR_Emp_DOB", emp.HR_Emp_DOB);
                cmd.Parameters.AddWithValue("@HR_Emp_Gender", emp.HR_Emp_Gender);
                cmd.Parameters.AddWithValue("@HR_Emp_Status", emp.HR_Emp_Status);
                cmd.Parameters.AddWithValue("@HR_Emp_NameWithInitials", emp.HR_Emp_NameWithInitials);
                cmd.Parameters.AddWithValue("@HR_Emp_fullName", emp.HR_Emp_fullName ?? "");
                cmd.Parameters.AddWithValue("@HR_Emp_AddressL1", emp.HR_Emp_AddressL1);
                cmd.Parameters.AddWithValue("@HR_Emp_AddressL2", emp.HR_Emp_AddressL2 ?? "");
                cmd.Parameters.AddWithValue("@HR_Emp_AddressL3", emp.HR_Emp_AddressL3 ?? "");
                cmd.Parameters.AddWithValue("@HR_EMP_updateBy", emp.HR_EMP_updateBy ?? "");
                cmd.Parameters.AddWithValue("@HR_EMP_updateDate", emp.HR_EMP_updateDate ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@HR_EMP_createBy", emp.HR_EMP_createBy ?? "");
                cmd.Parameters.AddWithValue("@HR_EMP_createDate", emp.HR_EMP_createDate ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@HR_Location_id", emp.HR_Location_id ?? "");
                cmd.Parameters.AddWithValue("@HR_Division_id", emp.HR_Division_id ?? "");
                cmd.Parameters.AddWithValue("@HR_Department_id", emp.HR_Department_id ?? "");
                cmd.Parameters.AddWithValue("@HR_hometown_id", emp.HR_hometown_id ?? "");
                cmd.Parameters.AddWithValue("@HR_Edu_id", emp.HR_Edu_id ?? "");
                cmd.Parameters.AddWithValue("@HR_Designation_id", emp.HR_Designation_id ?? "");

                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteEmployee(string empId)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();
                string query = "DELETE FROM HR_Employee_Details WHERE HR_Emp_id=@HR_Emp_id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@HR_Emp_id", empId);

              
                cmd.ExecuteNonQuery();
            }
        }

        public List<HR_Employee_Details> GetAllEmployees()
        {
            List<HR_Employee_Details> employees = new List<HR_Employee_Details>();
            using (SqlConnection con = new SqlConnection(_connectionString))
            {

                con.Open();
                string query = @"SELECT 
                    HR_Emp_id, HR_Emp_DOB, HR_Emp_Gender, HR_Emp_Status, HR_Emp_NameWithInitials, 
                    HR_Emp_fullName, HR_Emp_AddressL1, HR_Emp_AddressL2, HR_Emp_AddressL3,
                    HR_EMP_updateBy, HR_EMP_updateDate, HR_EMP_createBy, HR_EMP_createDate, 
                    HR_Location_id, HR_Division_id, HR_Department_id, HR_hometown_id, 
                    HR_Edu_id, HR_Designation_id ,HR_Edu_name
                    FROM HR_Employee_Details";

                SqlCommand cmd = new SqlCommand(query, con);


                
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        employees.Add(new HR_Employee_Details
                        {
                            HR_Emp_id = reader["HR_Emp_id"].ToString(),
                            HR_Emp_DOB = (DateTime)(reader["HR_Emp_DOB"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["HR_Emp_DOB"])),
                            HR_Emp_Gender = reader["HR_Emp_Gender"].ToString(),
                            HR_Emp_Status = reader["HR_Emp_Status"].ToString(),
                            HR_Emp_NameWithInitials = reader["HR_Emp_NameWithInitials"].ToString(),
                            HR_Emp_fullName = reader["HR_Emp_fullName"].ToString(),
                            HR_Emp_AddressL1 = reader["HR_Emp_AddressL1"].ToString(),
                            HR_Emp_AddressL2 = reader["HR_Emp_AddressL2"].ToString(),
                            HR_Emp_AddressL3 = reader["HR_Emp_AddressL3"].ToString(),
                            HR_EMP_updateBy = reader["HR_EMP_updateBy"].ToString(),
                            HR_EMP_updateDate = reader["HR_EMP_updateDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["HR_EMP_updateDate"]),
                            HR_EMP_createBy = reader["HR_EMP_createBy"].ToString(),
                            HR_EMP_createDate = reader["HR_EMP_createDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["HR_EMP_createDate"]),
                            HR_Location_id = reader["HR_Location_id"].ToString(),
                            HR_Division_id = reader["HR_Division_id"].ToString(),
                            HR_Department_id = reader["HR_Department_id"].ToString(),
                            HR_hometown_id = reader["HR_hometown_id"].ToString(),
                            HR_Edu_name = reader["HR_Edu_name"].ToString(),
                            HR_Designation_id = reader["HR_Designation_id"].ToString()
                        });
                    }
                }
            }
            return employees;
        }
    }
}

//using empmanagementAPI.Models;
//using System.Data.SqlClient;


//namespace empmanagementAPI.DAL
//{
//    public class HR_EmployeeDAL
//    {
//        private readonly string _connectionString;
//        public HR_EmployeeDAL(string connectionString)
//        {
//            _connectionString = connectionString;
//        }
//        public void AddEmployee(HR_Employee_Details emp)
//        {
//            using (SqlConnection con = new SqlConnection(_connectionString))
//            {
//                string query = @"INSERT INTO HR_Employee_Details
//                    (HR_Emp_id, HR_Emp_DOB, HR_Emp_Gender, HR_Emp_Status, HR_Emp_NameWithInitials, 
//                     HR_Emp_fullName, HR_Emp_AddressL1, HR_Emp_AddressL2, HR_Emp_AddressL3,
//                     HR_EMP_updateBy, HR_EMP_updateDate, HR_EMP_createBy, HR_EMP_createDate, 
//                     HR_Location_id, HR_Division_id, HR_Department_id, HR_hometown_id, 
//                     HR_Edu_id, HR_Designation_id)
//                    VALUES
//                    (@HR_Emp_id, @HR_Emp_DOB, @HR_Emp_Gender, @HR_Emp_Status, @HR_Emp_NameWithInitials, 
//                     @HR_Emp_fullName, @HR_Emp_AddressL1, @HR_Emp_AddressL2, @HR_Emp_AddressL3,
//                     @HR_EMP_updateBy, @HR_EMP_updateDate, @HR_EMP_createBy, @HR_EMP_createDate, 
//                     @HR_Location_id, @HR_Division_id, @HR_Department_id, @HR_hometown_id, 
//                     @HR_Edu_id, @HR_Designation_id)";

//                SqlCommand cmd = new SqlCommand(query, con);
//                cmd.Parameters.AddWithValue("@HR_Emp_id", emp.HR_Emp_id);
//                cmd.Parameters.AddWithValue("@HR_Emp_DOB", emp.HR_Emp_DOB);
//                cmd.Parameters.AddWithValue("@HR_Emp_Gender", emp.HR_Emp_Gender);
//                cmd.Parameters.AddWithValue("@HR_Emp_Status", emp.HR_Emp_Status);
//                cmd.Parameters.AddWithValue("@HR_Emp_NameWithInitials", emp.HR_Emp_NameWithInitials);
//                cmd.Parameters.AddWithValue("@HR_Emp_fullName", emp.HR_Emp_fullName ?? "");
//                cmd.Parameters.AddWithValue("@HR_Emp_AddressL1", emp.HR_Emp_AddressL1);
//                cmd.Parameters.AddWithValue("@HR_Emp_AddressL2", emp.HR_Emp_AddressL2 ?? "");
//                cmd.Parameters.AddWithValue("@HR_Emp_AddressL3", emp.HR_Emp_AddressL3 ?? "");
//                cmd.Parameters.AddWithValue("@HR_EMP_updateBy", emp.HR_EMP_updateBy ?? "");
//                cmd.Parameters.AddWithValue("@HR_EMP_updateDate", emp.HR_EMP_updateDate ?? (object)DBNull.Value);
//                cmd.Parameters.AddWithValue("@HR_EMP_createBy", emp.HR_EMP_createBy ?? "");
//                cmd.Parameters.AddWithValue("@HR_EMP_createDate", emp.HR_EMP_createDate ?? (object)DBNull.Value);
//                cmd.Parameters.AddWithValue("@HR_Location_id", emp.HR_Location_id);
//                cmd.Parameters.AddWithValue("@HR_Division_id", emp.HR_Division_id);
//                cmd.Parameters.AddWithValue("@HR_Department_id", emp.HR_Department_id);
//                cmd.Parameters.AddWithValue("@HR_hometown_id", emp.HR_hometown_id);
//                cmd.Parameters.AddWithValue("@HR_Edu_id", emp.HR_Edu_id);
//                cmd.Parameters.AddWithValue("@HR_Designation_id", emp.HR_Designation_id);
//                con.Open();

//                cmd.ExecuteNonQuery();
//            }
//        }
//        public void UpdateEmployee(HR_Employee_Details emp)
//        {
//            using (SqlConnection con = new SqlConnection(_connectionString))
//            {
//                string query = @"UPDATE HR_Employee_Details SET 
//                    HR_Emp_DOB=@HR_Emp_DOB, HR_Emp_Gender=@HR_Emp_Gender, HR_Emp_Status=@HR_Emp_Status,
//                    HR_Emp_NameWithInitials=@HR_Emp_NameWithInitials, HR_Emp_fullName=@HR_Emp_fullName,
//                    HR_Emp_AddressL1=@HR_Emp_AddressL1, HR_Emp_AddressL2=@HR_Emp_AddressL2, HR_Emp_AddressL3=@HR_Emp_AddressL3,
//                    HR_EMP_updateBy=@HR_EMP_updateBy, HR_EMP_updateDate=@HR_EMP_updateDate,
//                    HR_EMP_createBy=@HR_EMP_createBy, HR_EMP_createDate=@HR_EMP_createDate,
//                    HR_Location_id=@HR_Location_id, HR_Division_id=@HR_Division_id,
//                    HR_Department_id=@HR_Department_id, HR_hometown_id=@HR_hometown_id,
//                    HR_Edu_id=@HR_Edu_id, HR_Designation_id=@HR_Designation_id
//                    WHERE HR_Emp_id=@HR_Emp_id";

//                SqlCommand cmd = new SqlCommand(query, con);
//                cmd.Parameters.AddWithValue("@HR_Emp_id", emp.HR_Emp_id);
//                cmd.Parameters.AddWithValue("@HR_Emp_DOB", emp.HR_Emp_DOB);
//                cmd.Parameters.AddWithValue("@HR_Emp_Gender", emp.HR_Emp_Gender);
//                cmd.Parameters.AddWithValue("@HR_Emp_Status", emp.HR_Emp_Status);
//                cmd.Parameters.AddWithValue("@HR_Emp_NameWithInitials", emp.HR_Emp_NameWithInitials);
//                cmd.Parameters.AddWithValue("@HR_Emp_fullName", emp.HR_Emp_fullName ?? "");
//                cmd.Parameters.AddWithValue("@HR_Emp_AddressL1", emp.HR_Emp_AddressL1);
//                cmd.Parameters.AddWithValue("@HR_Emp_AddressL2", emp.HR_Emp_AddressL2 ?? "");
//                cmd.Parameters.AddWithValue("@HR_Emp_AddressL3", emp.HR_Emp_AddressL3 ?? "");
//                cmd.Parameters.AddWithValue("@HR_EMP_updateBy", emp.HR_EMP_updateBy ?? "");
//                cmd.Parameters.AddWithValue("@HR_EMP_updateDate", emp.HR_EMP_updateDate ?? (object)DBNull.Value);
//                cmd.Parameters.AddWithValue("@HR_EMP_createBy", emp.HR_EMP_createBy ?? "");
//                cmd.Parameters.AddWithValue("@HR_EMP_createDate", emp.HR_EMP_createDate ?? (object)DBNull.Value);
//                cmd.Parameters.AddWithValue("@HR_Location_id", emp.HR_Location_id);
//                cmd.Parameters.AddWithValue("@HR_Division_id", emp.HR_Division_id);
//                cmd.Parameters.AddWithValue("@HR_Department_id", emp.HR_Department_id);
//                cmd.Parameters.AddWithValue("@HR_hometown_id", emp.HR_hometown_id);
//                cmd.Parameters.AddWithValue("@HR_Edu_id", emp.HR_Edu_id);
//                cmd.Parameters.AddWithValue("@HR_Designation_id", emp.HR_Designation_id);

//                con.Open();
//                cmd.ExecuteNonQuery();
//            }
//        }
//        public void DeleteEmployee(string empId)
//        {
//            using (SqlConnection con = new SqlConnection(_connectionString))
//            {
//                string query = "DELETE FROM HR_Employee_Details WHERE HR_Emp_id=@HR_Emp_id";

//                SqlCommand cmd = new SqlCommand(query, con);
//                cmd.Parameters.AddWithValue("@HR_Emp_id", empId);

//                con.Open();
//                cmd.ExecuteNonQuery();
//            }
//        }
//        public List<HR_Employee_Details> GetAllEmployees()
//        {
//            List<HR_Employee_Details> employees = new List<HR_Employee_Details>();
//            using (SqlConnection con = new SqlConnection(_connectionString))
//            {
//                string query = @"SELECT 
//            HR_Emp_id, HR_Emp_DOB, HR_Emp_Gender, HR_Emp_Status, HR_Emp_NameWithInitials, 
//            HR_Emp_fullName, HR_Emp_AddressL1, HR_Emp_AddressL2, HR_Emp_AddressL3,
//            HR_EMP_updateBy, HR_EMP_updateDate, HR_EMP_createBy, HR_EMP_createDate, 
//            HR_Location_id, HR_Division_id, HR_Department_id, HR_hometown_id, 
//            HR_Edu_id, HR_Designation_id 
//            FROM HR_Employee_Details";

//                SqlCommand cmd = new SqlCommand(query, con);
//                con.Open();
//                using (SqlDataReader reader = cmd.ExecuteReader())
//                {
//                    while (reader.Read())
//                    {
//                        employees.Add(new HR_Employee_Details
//                        {
//                            HR_Emp_id = reader["HR_Emp_id"].ToString(),
//                            HR_Emp_DOB = (DateTime)(reader["HR_Emp_DOB"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["HR_Emp_DOB"])),
//                            HR_Emp_Gender = reader["HR_Emp_Gender"].ToString(),
//                            HR_Emp_Status = reader["HR_Emp_Status"].ToString(),
//                            HR_Emp_NameWithInitials = reader["HR_Emp_NameWithInitials"].ToString(),
//                            HR_Emp_fullName = reader["HR_Emp_fullName"].ToString(),
//                            HR_Emp_AddressL1 = reader["HR_Emp_AddressL1"].ToString(),
//                            HR_Emp_AddressL2 = reader["HR_Emp_AddressL2"].ToString(),
//                            HR_Emp_AddressL3 = reader["HR_Emp_AddressL3"].ToString(),
//                            HR_EMP_updateBy = reader["HR_EMP_updateBy"].ToString(),
//                            HR_EMP_updateDate = reader["HR_EMP_updateDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["HR_EMP_updateDate"]),
//                            HR_EMP_createBy = reader["HR_EMP_createBy"].ToString(),
//                            HR_EMP_createDate = reader["HR_EMP_createDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["HR_EMP_createDate"]),
//                            HR_Location_id = reader["HR_Location_id"].ToString(),
//                            HR_Division_id = reader["HR_Division_id"].ToString(),
//                            HR_Department_id = reader["HR_Department_id"].ToString(),
//                            HR_hometown_id = reader["HR_hometown_id"].ToString(),
//                            HR_Edu_id = reader["HR_Edu_id"].ToString(),
//                            HR_Designation_id = reader["HR_Designation_id"].ToString()
//                        });
//                    }
//                }
//            }
//            return employees;
//        }
//    }
//}
