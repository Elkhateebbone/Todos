using System.ComponentModel.DataAnnotations;

namespace Todos.DTOs
{
    public class CreateTodoDto
    {
        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string Title { get; set; }

        public bool? IsCompleted { get; set; } // optional
    }
}
