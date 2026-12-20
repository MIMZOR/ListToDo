using ListToDo.DTOs;
using ListToDo.Entity;
using ListToDo.Exceptions;
using ListToDo.Mappings;
using ListToDo.Repositories;

namespace ListToDo.Services
{
    public class TodoItemService : ITodoItemService
    {
        private readonly IUnitOfWork _unitOfWork;

        public TodoItemService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IReadOnlyList<TodoItemDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var items = await _unitOfWork.TodoItems.GetAllAsync(cancellationToken);
            return items.OrderBy(item => item.Id).Select(item => item.ToDto()).ToList();
        }

        public async Task<TodoItemDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var item = await _unitOfWork.TodoItems.GetByIdAsync(id, cancellationToken)
                ?? throw new NotFoundException($"Задача с ID {id} не найдена.");

            return item.ToDto();
        }

        public async Task<TodoItemDto> CreateAsync(
            CreateTodoItemDto dto,
            CancellationToken cancellationToken = default)
        {
            await EnsureTodoListExistsAsync(dto.TodoListId, cancellationToken);
            var tags = await ResolveTagsAsync(dto.TagIds, cancellationToken);

            var item = dto.ToEntity(tags);
            await _unitOfWork.TodoItems.AddAsync(item, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return item.ToDto();
        }

        public async Task UpdateAsync(
            int id,
            UpdateTodoItemDto dto,
            CancellationToken cancellationToken = default)
        {
            var item = await _unitOfWork.TodoItems.GetByIdAsync(id, cancellationToken)
                ?? throw new NotFoundException($"Задача с ID {id} не найдена.");

            await EnsureTodoListExistsAsync(dto.TodoListId, cancellationToken);
            var tags = await ResolveTagsAsync(dto.TagIds, cancellationToken);

            dto.ApplyTo(item, tags);
            _unitOfWork.TodoItems.Update(item);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var item = await _unitOfWork.TodoItems.GetByIdAsync(id, cancellationToken)
                ?? throw new NotFoundException($"Задача с ID {id} не найдена.");

            _unitOfWork.TodoItems.Remove(item);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        private async Task EnsureTodoListExistsAsync(int todoListId, CancellationToken cancellationToken)
        {
            if (!await _unitOfWork.TodoLists.ExistsAsync(todoListId, cancellationToken))
            {
                throw new ValidationException("TodoListId", $"Список задач с ID {todoListId} не найден.");
            }
        }

        private async Task<List<Tag>> ResolveTagsAsync(
            IEnumerable<int>? tagIds,
            CancellationToken cancellationToken)
        {
            var ids = (tagIds ?? Enumerable.Empty<int>()).Distinct().ToList();

            if (ids.Any(id => id <= 0))
            {
                throw new ValidationException("TagIds", "Идентификаторы тегов должны быть положительными числами.");
            }

            if (ids.Count == 0)
            {
                return new List<Tag>();
            }

            var tags = await _unitOfWork.Tags.GetByIdsAsync(ids, cancellationToken);
            var missingIds = ids
                .Except(tags.Select(tag => tag.Id))
                .OrderBy(id => id)
                .ToList();

            if (missingIds.Count > 0)
            {
                throw new ValidationException(
                    "TagIds",
                    $"Теги с ID {string.Join(", ", missingIds)} не найдены.");
            }

            return tags;
        }
    }
}
