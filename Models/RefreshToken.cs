namespace Todos.Models
{
    public class RefreshToken
    {

        public string Token { get; set; }
        public DateTime ExpiryDate { get; set; }
        public bool IsExpired => DateTime.UtcNow >= ExpiryDate;
    }
}
