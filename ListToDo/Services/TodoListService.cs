using ListToDo.DTOs;
using ListToDo.Exceptions;
using ListToDo.Mappings;
using ListToDo.Repositories;

namespace ListToDo.Services
{
    public class TodoListService : ITodoListService
    {
        private readonly IUnitOfWork _unitOfWork;

        public TodoListService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IReadOnlyList<TodoListDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var lists = await _unitOfWork.TodoLists.GetAllAsync(cancellationToken);
            return lists.OrderBy(list => list.Id).Select(list => list.ToDto()).ToList();
        }

        public async Task<TodoListDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var list = await _unitOfWork.TodoLists.GetByIdAsync(id, cancellationToken)
                ?? throw new NotFoundException($"Список задач с ID {id} не найден.");

            return list.ToDto();
        }

        public async Task<TodoListDto> CreateAsync(
            CreateTodoListDto dto,
            CancellationToken cancellationToken = default)
        {
            await EnsureUserExistsAsync(dto.UserId, cancellationToken);

            var list = dto.ToEntity();
            await _unitOfWork.TodoLists.AddAsync(list, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return list.ToDto();
        }

        public async Task UpdateAsync(
            int id,
            UpdateTodoListDto dto,
            CancellationToken cancellationToken = default)
        {
            var list = await _unitOfWork.TodoLists.GetByIdAsync(id, cancellationToken)
                ?? throw new NotFoundException($"Список задач с ID {id} не найден.");

            await EnsureUserExistsAsync(dto.UserId, cancellationToken);

            dto.ApplyTo(list);
            _unitOfWork.TodoLists.Update(list);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var list = await _unitOfWork.TodoLists.GetByIdAsync(id, cancellationToken)
                ?? throw new NotFoundException($"Список задач с ID {id} не найден.");

            _unitOfWork.TodoLists.Remove(list);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        private async Task EnsureUserExistsAsync(int userId, CancellationToken cancellationToken)
        {
            if (!await _unitOfWork.Users.ExistsAsync(userId, cancellationToken))
            {
                throw new ValidationException("UserId", $"Пользователь с ID {userId} не найден.");
            }
        }
    }
}
