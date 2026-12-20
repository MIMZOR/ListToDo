using ListToDo.DTOs;

namespace ListToDo.Services
{
    public interface ITodoItemService
    {
        Task<IReadOnlyList<TodoItemDto>> GetAllAsync(CancellationToken cancellationToken = default);

        Task<TodoItemDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<TodoItemDto> CreateAsync(CreateTodoItemDto dto, CancellationToken cancellationToken = default);

        Task UpdateAsync(int id, UpdateTodoItemDto dto, CancellationToken cancellationToken = default);

        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
