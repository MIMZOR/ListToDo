using ListToDo.Entity;
using ListToDo.Services;

namespace ListToDo.Repositories
{
    public class TodoListRepository : Repository<TodoList>, ITodoListRepository
    {
        public TodoListRepository(AppDbContext context) : base(context)
        {
        }
    }
}
