using Microsoft.EntityFrameworkCore;
using WebappWithEntity.Abstraction;
using WebappWithEntity.Models;

namespace WebappWithEntity.Persistence
{
    public class UserDbContext : DbContext , IUserDbContext
    {
        public UserDbContext(DbContextOptions<UserDbContext> option) : base(option)
        {

        }

        public DbSet<User> Users { get; set; }

    }
}
