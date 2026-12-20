using System.ComponentModel.DataAnnotations;

namespace ListToDo.DTOs
{
    public class TodoListDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public int UserId { get; set; }
    }

    public class CreateTodoListDto
    {
        [Required(ErrorMessage = "Поле 'Title' обязательно для заполнения.")]
        [StringLength(200, ErrorMessage = "Поле 'Title' не должно превышать 200 символов.")]
        public string Title { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Поле 'UserId' должно быть положительным числом.")]
        public int UserId { get; set; }
    }

    public class UpdateTodoListDto
    {
        [Required(ErrorMessage = "Поле 'Title' обязательно для заполнения.")]
        [StringLength(200, ErrorMessage = "Поле 'Title' не должно превышать 200 символов.")]
        public string Title { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Поле 'UserId' должно быть положительным числом.")]
        public int UserId { get; set; }
    }
}
