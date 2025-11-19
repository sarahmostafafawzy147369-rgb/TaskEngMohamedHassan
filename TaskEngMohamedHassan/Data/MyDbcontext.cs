using Microsoft.EntityFrameworkCore;
using TaskEngMohamedHassan.Models;

namespace TaskEngMohamedHassan.Data
{
    public class MyDbcontext : DbContext
    {
        public MyDbcontext(DbContextOptions<MyDbcontext> options) : base(options) { }
       public DbSet<User> users { get; set; }
        public DbSet<Product> products { get; set; }
       
        
        
    }
}
