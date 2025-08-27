using Microsoft.EntityFrameworkCore;
using empmanagementAPI.Models;
namespace empmanagementAPI.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        { }
        public DbSet<HR_Division_Details> HR_Division_Details { get; set; }
        public DbSet<HR_Department_Details> HR_Department_Details { get; set; }
        public DbSet<HR_Location_Details> HR_Location_Details { get; set; }
        public DbSet<HR_HomeTown_Details> HR_HomeTown_Details { get; set; }
        public DbSet<HR_Education_Details> HR_Education_Details { get; set; }
        public DbSet<HR_Designation_Details> HR_Designation_Details { get; set; }
        public DbSet<HR_Employee_Details> HR_Employee_Details { get; set; }

    }
}
