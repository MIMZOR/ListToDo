using System.ComponentModel.DataAnnotations;

namespace ListToDo.DTOs
{
    public class TagDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;
    }

    public class CreateTagDto
    {
        [Required(ErrorMessage = "Поле 'Name' обязательно для заполнения.")]
        [StringLength(100, ErrorMessage = "Поле 'Name' не должно превышать 100 символов.")]
        public string Name { get; set; } = string.Empty;
    }

    public class UpdateTagDto
    {
        [Required(ErrorMessage = "Поле 'Name' обязательно для заполнения.")]
        [StringLength(100, ErrorMessage = "Поле 'Name' не должно превышать 100 символов.")]
        public string Name { get; set; } = string.Empty;
    }
}
