using ListToDo.Entity;

namespace ListToDo.Repositories
{
    public interface IUserRepository : IRepository<User>
    {
        Task<bool> EmailExistsAsync(
            string email,
            int? excludeUserId = null,
            CancellationToken cancellationToken = default);
    }
}
