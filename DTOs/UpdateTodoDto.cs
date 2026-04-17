using System.ComponentModel.DataAnnotations;

namespace Todos.DTOs
{
    public class UpdateTodoDto
    {

        [Required]
        public int Id { get; set; }

        [Required]
        [MinLength(3)]
        [MaxLength(100)]
        public string Title { get; set; }

        public bool IsCompleted { get; set; }
    }
}
