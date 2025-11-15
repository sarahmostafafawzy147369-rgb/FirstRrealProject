using FirstRrealProject.Models;
using Microsoft.EntityFrameworkCore;

namespace FirstRrealProject.Data
{
    public class MyDbcontext:DbContext
    {
       public MyDbcontext( DbContextOptions<MyDbcontext> options):base(options) { }
        public DbSet<User>users { get; set; }
    }
}
