using ListToDo.DTOs;

namespace ListToDo.Services
{
    public interface IUserService
    {
        Task<IReadOnlyList<UserDto>> GetAllAsync(CancellationToken cancellationToken = default);

        Task<UserDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<UserDto> CreateAsync(CreateUserDto dto, CancellationToken cancellationToken = default);

        Task UpdateAsync(int id, UpdateUserDto dto, CancellationToken cancellationToken = default);

        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
