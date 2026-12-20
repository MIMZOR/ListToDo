using ListToDo.DTOs;

namespace ListToDo.Services
{
    public interface ITagService
    {
        Task<IReadOnlyList<TagDto>> GetAllAsync(CancellationToken cancellationToken = default);

        Task<TagDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<TagDto> CreateAsync(CreateTagDto dto, CancellationToken cancellationToken = default);

        Task UpdateAsync(int id, UpdateTagDto dto, CancellationToken cancellationToken = default);

        Task DeleteAsync(int id, CancellationToken cancellationToken = default);
    }
}
