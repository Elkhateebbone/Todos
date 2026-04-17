using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Todos.DTOs;
using Todos.IRepository;
using Todos.Models;

namespace Todos.Services
{
    public class TodoService
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public TodoService(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }
        public async Task<TodoDto?> GetByIdAsync(int id)
        {

            var todo = await _uow.Todos.GetByIdAsync(id);

            return todo == null ? null : _mapper.Map<TodoDto>(todo);
        }
        public async Task<List<TodoDto>> GetAll(string userId)
        {

            var todos = await _uow.Todos.GetAllByUserAsync(userId);

            return _mapper.Map<List<TodoDto>>(todos);
        }

        public async Task Create(CreateTodoDto dto, string userId)
        {
            var todo = _mapper.Map<Todo>(dto);

            todo.UserId = userId;
            todo.IsCompleted = false;

            await _uow.Todos.AddAsync(todo);
            await _uow.SaveAsync();
        }
        public async Task<bool> Delete(int id, string userId)
        {
            var todo = await _uow.Todos.GetByIdAsync(id);

            if (todo == null || todo.UserId != userId)
                return false;

            _uow.Todos.Delete(todo);
            await _uow.SaveAsync();

            return true;
        }
        public async Task<PagedResult<TodoDto>> GetPaged(string userId, TodoQueryParams param)
        {
            var result = await _uow.Todos.GetPagedAsync(userId, param);

            return new PagedResult<TodoDto>
            {
                Items = _mapper.Map<List<TodoDto>>(result.Items),
                Page = result.Page,
                PageSize = result.PageSize,
                TotalCount = result.TotalCount,
                TotalPages = result.TotalPages
            };
        }
        public async Task<bool> Update(UpdateTodoDto dto, string userId)
        {
            var todo = await _uow.Todos.GetByIdAsync(dto.Id);

            if (todo == null || todo.UserId != userId)
                return false;

            // 🔥 أهم سطر
            _mapper.Map(dto, todo);

            await _uow.Todos.UpdateAsync(todo);
            await _uow.SaveAsync();

            return true;

        }
    }
}