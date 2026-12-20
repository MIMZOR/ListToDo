using ListToDo.Services;

namespace ListToDo.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Users = new UserRepository(context);
            TodoLists = new TodoListRepository(context);
            TodoItems = new TodoItemRepository(context);
            Tags = new TagRepository(context);
        }

        public IUserRepository Users { get; }

        public ITodoListRepository TodoLists { get; }

        public ITodoItemRepository TodoItems { get; }

        public ITagRepository Tags { get; }

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return _context.SaveChangesAsync(cancellationToken);
        }
    }
}
