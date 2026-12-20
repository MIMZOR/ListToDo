namespace ListToDo.Repositories
{
    public interface IRepository<T> where T : class
    {
        // Получение сущности по ID.
        Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        // Получение всех сущностей.
        Task<IReadOnlyList<T>> GetAllAsync(CancellationToken cancellationToken = default);

        // Добавление новой сущности в контекст (без сохранения).
        Task AddAsync(T entity, CancellationToken cancellationToken = default);

        // Отметка существующей сущности как изменённой.
        void Update(T entity);

        // Отметка сущности как удалённой.
        void Remove(T entity);

        // Проверка существования сущности по ID.
        Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);
    }
}
