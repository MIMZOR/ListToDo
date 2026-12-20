using ListToDo.DTOs;
using ListToDo.Exceptions;
using ListToDo.Mappings;
using ListToDo.Repositories;

namespace ListToDo.Services
{
    public class TagService : ITagService
    {
        private readonly IUnitOfWork _unitOfWork;

        public TagService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IReadOnlyList<TagDto>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var tags = await _unitOfWork.Tags.GetAllAsync(cancellationToken);
            return tags.OrderBy(tag => tag.Id).Select(tag => tag.ToDto()).ToList();
        }

        public async Task<TagDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            var tag = await _unitOfWork.Tags.GetByIdAsync(id, cancellationToken)
                ?? throw new NotFoundException($"Тег с ID {id} не найден.");

            return tag.ToDto();
        }

        public async Task<TagDto> CreateAsync(CreateTagDto dto, CancellationToken cancellationToken = default)
        {
            var tag = dto.ToEntity();

            if (await _unitOfWork.Tags.NameExistsAsync(tag.Name, cancellationToken: cancellationToken))
            {
                throw new ConflictException($"Тег с названием '{tag.Name}' уже существует.");
            }

            await _unitOfWork.Tags.AddAsync(tag, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return tag.ToDto();
        }

        public async Task UpdateAsync(int id, UpdateTagDto dto, CancellationToken cancellationToken = default)
        {
            var tag = await _unitOfWork.Tags.GetByIdAsync(id, cancellationToken)
                ?? throw new NotFoundException($"Тег с ID {id} не найден.");

            var name = dto.Name.Trim();
            if (await _unitOfWork.Tags.NameExistsAsync(name, id, cancellationToken))
            {
                throw new ConflictException($"Тег с названием '{name}' уже существует.");
            }

            dto.ApplyTo(tag);
            _unitOfWork.Tags.Update(tag);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            var tag = await _unitOfWork.Tags.GetByIdAsync(id, cancellationToken)
                ?? throw new NotFoundException($"Тег с ID {id} не найден.");

            _unitOfWork.Tags.Remove(tag);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
