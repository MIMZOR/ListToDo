using ListToDo.Entity;
using ListToDo.Services;
using Microsoft.EntityFrameworkCore;

namespace ListToDo.Repositories
{
    public class TagRepository : Repository<Tag>, ITagRepository
    {
        public TagRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<Tag>> GetByIdsAsync(
            IEnumerable<int> ids,
            CancellationToken cancellationToken = default)
        {
            var distinctIds = ids.Distinct().ToList();

            return await _context.Tags
                .Where(tag => distinctIds.Contains(tag.Id))
                .ToListAsync(cancellationToken);
        }

        public async Task<bool> NameExistsAsync(
            string name,
            int? excludeTagId = null,
            CancellationToken cancellationToken = default)
        {
            return await _context.Tags.AnyAsync(
                tag => tag.Name == name && (!excludeTagId.HasValue || tag.Id != excludeTagId.Value),
                cancellationToken);
        }
    }
}
