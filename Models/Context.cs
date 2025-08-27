using Microsoft.EntityFrameworkCore;

namespace BincomTest.Models
{
    public class Context : DbContext
    {

        public Context(DbContextOptions<Context> dbContextOptions) : base(dbContextOptions)
        {

        }

        public DbSet<User> User { get; set; }


    }
}
