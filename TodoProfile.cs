using AutoMapper;
using Todos.DTOs;
using Todos.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Todos
{
    public class TodoProfile: Profile
    {
        public TodoProfile()
        {
            CreateMap<Todo, TodoDto>();

            CreateMap<CreateTodoDto, Todo>();

            CreateMap<UpdateTodoDto, Todo>();
        }
    }
}
