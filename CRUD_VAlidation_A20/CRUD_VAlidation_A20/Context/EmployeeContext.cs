using CRUD_VAlidation_A20.Models;
using Microsoft.EntityFrameworkCore;

namespace CRUD_VAlidation_A20.Context
{
    public class EmployeeContext : DbContext
    {
        public EmployeeContext(DbContextOptions<EmployeeContext> options) : base(options)
        {

        }

        public DbSet<Employee> employees { get; set; }
    }
}
