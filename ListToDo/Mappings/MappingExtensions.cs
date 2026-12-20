using ListToDo.DTOs;
using ListToDo.Entity;

namespace ListToDo.Mappings
{
    /// <summary>
    /// Методы расширения для преобразования сущностей в DTO и DTO в сущности.
    /// </summary>
    public static class MappingExtensions
    {
        public static UserDto ToDto(this User user)
        {
            return new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email
            };
        }

        public static User ToEntity(this CreateUserDto dto)
        {
            return new User
            {
                Name = dto.Name.Trim(),
                Email = dto.Email.Trim().ToLowerInvariant()
            };
        }

        public static void ApplyTo(this UpdateUserDto dto, User user)
        {
            user.Name = dto.Name.Trim();
            user.Email = dto.Email.Trim().ToLowerInvariant();
        }

        public static TodoListDto ToDto(this TodoList list)
        {
            return new TodoListDto
            {
                Id = list.Id,
                Title = list.Title,
                UserId = list.UserId
            };
        }

        public static TodoList ToEntity(this CreateTodoListDto dto)
        {
            return new TodoList
            {
                Title = dto.Title.Trim(),
                UserId = dto.UserId
            };
        }

        public static void ApplyTo(this UpdateTodoListDto dto, TodoList list)
        {
            list.Title = dto.Title.Trim();
            list.UserId = dto.UserId;
        }

        public static TodoItemDto ToDto(this TodoItem item)
        {
            return new TodoItemDto
            {
                Id = item.Id,
                Title = item.Title,
                Description = item.Description,
                IsCompleted = item.IsCompleted,
                TodoListId = item.TodoListId,
                Tags = item.Tags
                    .OrderBy(tag => tag.Id)
                    .Select(tag => tag.ToDto())
                    .ToList()
            };
        }

        public static TodoItem ToEntity(this CreateTodoItemDto dto, IEnumerable<Tag> tags)
        {
            var item = new TodoItem
            {
                Title = dto.Title.Trim(),
                Description = NormalizeDescription(dto.Description),
                IsCompleted = dto.IsCompleted,
                TodoListId = dto.TodoListId
            };

            foreach (var tag in tags)
            {
                item.Tags.Add(tag);
            }

            return item;
        }

        public static void ApplyTo(this UpdateTodoItemDto dto, TodoItem item, IEnumerable<Tag> tags)
        {
            item.Title = dto.Title.Trim();
            item.Description = NormalizeDescription(dto.Description);
            item.IsCompleted = dto.IsCompleted;
            item.TodoListId = dto.TodoListId;

            item.Tags.Clear();
            foreach (var tag in tags)
            {
                item.Tags.Add(tag);
            }
        }

        public static TagDto ToDto(this Tag tag)
        {
            return new TagDto
            {
                Id = tag.Id,
                Name = tag.Name
            };
        }

        public static Tag ToEntity(this CreateTagDto dto)
        {
            return new Tag
            {
                Name = dto.Name.Trim()
            };
        }

        public static void ApplyTo(this UpdateTagDto dto, Tag tag)
        {
            tag.Name = dto.Name.Trim();
        }

        private static string? NormalizeDescription(string? description)
        {
            return string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        }
    }
}
