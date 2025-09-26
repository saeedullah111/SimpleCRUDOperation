using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using SimpleCRUDOperation.Models;

namespace SimpleCRUDOperation
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options     ) : base(options)
        {
           
          
         }

        protected ApplicationDbContext()
        {

        }

        public DbSet<Student> Students { get; set; }
    }
}
