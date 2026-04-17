using Todos.Models;

namespace Todos.IRepository
{
    public interface ITodoRepository
    {


        Task<List<Todo>> GetAllByUserAsync(string userId);
        Task<List<Todo>> GetPagedAsync(string userId, int page, int pageSize, bool? isCompleted);
        Task<Todo?> GetByIdAsync(int id);
        Task AddAsync(Todo todo);
        void Delete(Todo todo);
        Task UpdateAsync(Todo todo);
        IQueryable<Todo> GetQueryable(string userId);
         Task<PagedResult<Todo>> GetPagedAsync(string userId, TodoQueryParams param);
    }
}
