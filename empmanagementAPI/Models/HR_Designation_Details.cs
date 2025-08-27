namespace empmanagementAPI.Models
{
    public class HR_Designation_Details
    {
        internal string? HR_Designationd_details;

        public string HR_Designation_id { get; set; }
        public string HR_Designation_details { get; set; }
        //public string HR_Designation_status { get; set; }
        public string? HR_Designation_status { get; internal set; }
    }
}
