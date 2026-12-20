using ListToDo.DTOs;

namespace ListToDo.Services
{
    public interface ITodoListService
    {
        Task<IReadOnlyList<TodoListDto>> GetAllAsync(CancellationToken cancellationToken = default);

        Task<TodoListDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<TodoListDto> CreateAsync(CreateTodoListDto dto, CancellationToken cancellationToken = default);

        Task UpdateAsync(int id, UpdateTodoListDto dto, CancellationToken cancellationToken = default);

        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
