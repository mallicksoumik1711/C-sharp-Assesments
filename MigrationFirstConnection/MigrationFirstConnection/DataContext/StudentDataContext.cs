using MigrationFirstConnection.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MigrationFirstConnection.DataContext
{
    public class StudentDataContext : DbContext
    {
        public StudentDataContext()
        {

        }
        public StudentDataContext(DbContextOptions<StudentDataContext> options) : base(options)
        {
        }
        public DbSet<Student> students { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var connectionString = "server=localhost;port=3306;database=MigrationStudentDetails;user=root;password=Mysql@12345;";
                optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
            }
        }

    }
}
