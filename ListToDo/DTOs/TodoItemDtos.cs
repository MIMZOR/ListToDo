using System.ComponentModel.DataAnnotations;

namespace ListToDo.DTOs
{
    public class TodoItemDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool IsCompleted { get; set; }

        public int TodoListId { get; set; }

        public List<TagDto> Tags { get; set; } = new();
    }

    public class CreateTodoItemDto
    {
        [Required(ErrorMessage = "Поле 'Title' обязательно для заполнения.")]
        [StringLength(200, ErrorMessage = "Поле 'Title' не должно превышать 200 символов.")]
        public string Title { get; set; } = string.Empty;

        [StringLength(2000, ErrorMessage = "Поле 'Description' не должно превышать 2000 символов.")]
        public string? Description { get; set; }

        public bool IsCompleted { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Поле 'TodoListId' должно быть положительным числом.")]
        public int TodoListId { get; set; }

        public List<int>? TagIds { get; set; }
    }

    public class UpdateTodoItemDto
    {
        [Required(ErrorMessage = "Поле 'Title' обязательно для заполнения.")]
        [StringLength(200, ErrorMessage = "Поле 'Title' не должно превышать 200 символов.")]
        public string Title { get; set; } = string.Empty;

        [StringLength(2000, ErrorMessage = "Поле 'Description' не должно превышать 2000 символов.")]
        public string? Description { get; set; }

        public bool IsCompleted { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Поле 'TodoListId' должно быть положительным числом.")]
        public int TodoListId { get; set; }

        public List<int>? TagIds { get; set; }
    }
}
