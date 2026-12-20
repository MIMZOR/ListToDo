using System.ComponentModel.DataAnnotations;

namespace ListToDo.DTOs
{
    public class UserDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;
    }

    public class CreateUserDto
    {
        [Required(ErrorMessage = "Поле 'Name' обязательно для заполнения.")]
        [StringLength(100, ErrorMessage = "Поле 'Name' не должно превышать 100 символов.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Поле 'Email' обязательно для заполнения.")]
        [EmailAddress(ErrorMessage = "Поле 'Email' должно содержать корректный адрес электронной почты.")]
        [StringLength(150, ErrorMessage = "Поле 'Email' не должно превышать 150 символов.")]
        public string Email { get; set; } = string.Empty;
    }

    public class UpdateUserDto
    {
        [Required(ErrorMessage = "Поле 'Name' обязательно для заполнения.")]
        [StringLength(100, ErrorMessage = "Поле 'Name' не должно превышать 100 символов.")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Поле 'Email' обязательно для заполнения.")]
        [EmailAddress(ErrorMessage = "Поле 'Email' должно содержать корректный адрес электронной почты.")]
        [StringLength(150, ErrorMessage = "Поле 'Email' не должно превышать 150 символов.")]
        public string Email { get; set; } = string.Empty;
    }
}
