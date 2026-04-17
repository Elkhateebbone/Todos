using Todos.Data;
using Todos.IRepository;

namespace Todos.Repository
{
    public class UnitOfWork : IUnitOfWork
    {

        private readonly AppDbContext _context;

        public ITodoRepository Todos { get; }

        public UnitOfWork(AppDbContext context)
        {
            _context = context;
            Todos = new TodoRepository(_context);
        }

        public async Task<int> SaveAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
