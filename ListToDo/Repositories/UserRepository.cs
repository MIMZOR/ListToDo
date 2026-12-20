using ListToDo.Entity;
using ListToDo.Services;
using Microsoft.EntityFrameworkCore;

namespace ListToDo.Repositories
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        public UserRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<bool> EmailExistsAsync(
            string email,
            int? excludeUserId = null,
            CancellationToken cancellationToken = default)
        {
            return await _context.Users.AnyAsync(
                user => user.Email == email && (!excludeUserId.HasValue || user.Id != excludeUserId.Value),
                cancellationToken);
        }
    }
}
