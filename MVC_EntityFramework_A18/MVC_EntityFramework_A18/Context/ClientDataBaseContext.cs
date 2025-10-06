using Microsoft.EntityFrameworkCore;
using MVC_EntityFramework_A18.Models;

namespace MVC_EntityFramework_A18.Context
{
    public class ClientDataBaseContext : DbContext
    {
         public ClientDataBaseContext(DbContextOptions<ClientDataBaseContext> options) : base(options)
         {
         }

         public DbSet<Client> clients { get; set; }
    }
}
