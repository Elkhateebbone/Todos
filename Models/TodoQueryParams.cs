namespace Todos.Models
{
    public class TodoQueryParams
    {

        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 5;

        public string? Search { get; set; }

        public bool? IsCompleted { get; set; }
    
}
}
