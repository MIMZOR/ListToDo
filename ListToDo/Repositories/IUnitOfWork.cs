namespace ListToDo.Repositories
{
    /// <summary>
    /// Единая точка доступа к репозиториям и сохранению изменений.
    /// </summary>
    public interface IUnitOfWork
    {
        IUserRepository Users { get; }

        ITodoListRepository TodoLists { get; }

        ITodoItemRepository TodoItems { get; }

        ITagRepository Tags { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
