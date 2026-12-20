using ListToDo.Entity;
using ListToDo.Services;
using Microsoft.EntityFrameworkCore;

namespace ListToDo.Repositories
{
    public class TodoItemRepository : Repository<TodoItem>, ITodoItemRepository
    {
        public TodoItemRepository(AppDbContext context) : base(context)
        {
        }

        public override async Task<TodoItem?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            return await _context.TodoItems
                .Include(item => item.Tags)
                .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        }

        public override async Task<IReadOnlyList<TodoItem>> GetAllAsync(
            CancellationToken cancellationToken = default)
        {
            return await _context.TodoItems
                .AsNoTracking()
                .Include(item => item.Tags)
                .AsSplitQuery()
                .ToListAsync(cancellationToken);
        }
    }
}
