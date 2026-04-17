using Microsoft.EntityFrameworkCore;
using Todos.Data;
using Todos.IRepository;
using Todos.Models;

namespace Todos.Repository
{
    public class TodoRepository : ITodoRepository
    {
        private readonly AppDbContext _context;

        public TodoRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task UpdateAsync(Todo todo)
        {
            _context.Todos.Update(todo);
        }
        public async Task<List<Todo>> GetAllByUserAsync(string userId)
        {
            return await _context.Todos
                .Where(x => x.UserId == userId)
                .ToListAsync();
        }
        public async Task<PagedResult<Todo>> GetPagedAsync(string userId, TodoQueryParams param)
        {
            var query = _context.Todos
                .Where(x => x.UserId == userId)
                .AsQueryable();

            // 🔍 Search
            if (!string.IsNullOrEmpty(param.Search))
            {
                query = query.Where(x => x.Title.Contains(param.Search));
            }

            // 🎯 Filter
            if (param.IsCompleted.HasValue)
            {
                query = query.Where(x => x.IsCompleted == param.IsCompleted);
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .Skip((param.Page - 1) * param.PageSize)
                .Take(param.PageSize)
                .ToListAsync();

            return new PagedResult<Todo>
            {
                Items = items,
                Page = param.Page,
                PageSize = param.PageSize,
                TotalCount = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)param.PageSize)
            };
        }
        public IQueryable<Todo> GetQueryable(string userId)
        {
            return _context.Todos.Where(x => x.UserId == userId);
        }

        public async Task<Todo?> GetByIdAsync(int id)
        {
            return await _context.Todos.FindAsync(id);
        }

        public async Task AddAsync(Todo todo)   
        {
            await _context.Todos.AddAsync(todo);
        }
        public void Delete(Todo todo)
        {
            _context.Todos.Remove(todo);
        }

        public async Task<List<Todo>> GetPagedAsync(string userId, int page, int pageSize, bool? isCompleted)
        {
            var query = _context.Todos
                .Where(t => t.UserId == userId);

            if (isCompleted.HasValue)
                query = query.Where(t => t.IsCompleted == isCompleted.Value);

            return await query
                .OrderByDescending(t => t.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }
    }
}
