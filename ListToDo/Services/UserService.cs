using ListToDo.DTOs;
using ListToDo.Exceptions;
using ListToDo.Mappings;
using ListToDo.Repositories;

namespace ListToDo.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _unitOfWork;

        public UserService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IReadOnlyList<UserDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var users = await _unitOfWork.Users.GetAllAsync(cancellationToken);
            return users.OrderBy(user => user.Id).Select(user => user.ToDto()).ToList();
        }

        public async Task<UserDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id, cancellationToken)
                ?? throw new NotFoundException($"Пользователь с ID {id} не найден.");

            return user.ToDto();
        }

        public async Task<UserDto> CreateAsync(CreateUserDto dto, CancellationToken cancellationToken = default)
        {
            var user = dto.ToEntity();

            if (await _unitOfWork.Users.EmailExistsAsync(user.Email, cancellationToken: cancellationToken))
            {
                throw new ConflictException($"Пользователь с email '{user.Email}' уже существует.");
            }

            await _unitOfWork.Users.AddAsync(user, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return user.ToDto();
        }

        public async Task UpdateAsync(int id, UpdateUserDto dto, CancellationToken cancellationToken = default)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id, cancellationToken)
                ?? throw new NotFoundException($"Пользователь с ID {id} не найден.");

            var email = dto.Email.Trim().ToLowerInvariant();
            if (await _unitOfWork.Users.EmailExistsAsync(email, id, cancellationToken))
            {
                throw new ConflictException($"Пользователь с email '{email}' уже существует.");
            }

            dto.ApplyTo(user);
            _unitOfWork.Users.Update(user);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(id, cancellationToken)
                ?? throw new NotFoundException($"Пользователь с ID {id} не найден.");

            _unitOfWork.Users.Remove(user);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
