using Microsoft.EntityFrameworkCore;
using WebappWithEntity.Models;

namespace WebappWithEntity.Abstraction
{
    public interface IUserDbContext
    {
        public DbSet<User> Users { get; set; }

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
       
    }
}
