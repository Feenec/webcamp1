using Microsoft.EntityFrameworkCore;
using webcamp.Models;

namespace webcamp.Models.Data
{
    public class Db : DbContext
    {
        public Db(DbContextOptions<Db> options)
            : base(options)
        {
        }

        public DbSet<Registration> Registrations { get; set; }
    }
}