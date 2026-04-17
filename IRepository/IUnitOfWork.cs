namespace Todos.IRepository
{
    public interface IUnitOfWork
    {

        ITodoRepository Todos { get; }
        Task<int> SaveAsync();
    }
}
