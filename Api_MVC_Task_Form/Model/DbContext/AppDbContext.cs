
using Microsoft.EntityFrameworkCore;
using Api_MVC_Task_Form.Model;

namespace Api_MVC_Task_Form
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {

        }

        public DbSet<User> Applicants { get; set; }
     
    }
}
