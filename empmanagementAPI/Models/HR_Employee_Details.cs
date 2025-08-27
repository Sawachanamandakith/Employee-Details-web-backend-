namespace empmanagementAPI.Models
{
    public class HR_Employee_Details
    {
        public string HR_Emp_id { get; set; }
        public DateTime HR_Emp_DOB  { get; set; }
        public string HR_Emp_Gender { get; set; }
        public string HR_Emp_Status { get; set; }
        public string HR_Emp_NameWithInitials { get; set; }
        public string HR_Emp_fullName { get; set; }
        public string HR_Emp_AddressL1 { get; set; }
        public string HR_Emp_AddressL2 { get; set; }
        public string HR_Emp_AddressL3 { get; set; }
        public string HR_EMP_updateBy { get; set; }
        public DateTime? HR_EMP_updateDate { get; set; }
        public string HR_EMP_createBy { get; set; }
        public DateTime? HR_EMP_createDate { get; set; }
        public string HR_Location_name { get; set; }
        public string HR_Division_name { get; set; }
        public string HR_Department_name { get; set; }
        public string HR_hometown_name { get; set; }
        public string HR_Edu_name { get; set; }
        public string HR_Designation_name { get; set; }

        public string HR_Location_id { get; set; }
        public string HR_Division_id { get; set; }
        public string HR_Department_id { get; set; }
        public string HR_hometown_id { get; set; }
        public string HR_Edu_id { get; set; }
        
        
        public string HR_Designation_id { get; set; }

    }
}
