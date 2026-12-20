using ListToDo.Entity;

namespace ListToDo.Repositories
{
    public interface ITagRepository : IRepository<Tag>
    {
        Task<List<Tag>> GetByIdsAsync(
            IEnumerable<int> ids,
            CancellationToken cancellationToken = default);

        Task<bool> NameExistsAsync(
            string name,
            int? excludeTagId = null,
            CancellationToken cancellationToken = default);
    }
}
