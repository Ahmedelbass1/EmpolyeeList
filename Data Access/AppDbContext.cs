using Microsoft.EntityFrameworkCore;
using EmployeeList.Models;

namespace EmployeeList.Data_Access
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Cmodel> Tasks { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Data Source=ELBASS\\SQLExpress; Initial Catalog= ToDlist;Integrated Security=True;Encrypt=True;Trust Server Certificate=True;");
        }
    }
}
