namespace BlogManagementAPI.Domain.DTOs.Auth
{
    public class LoginResponse
    {

        public int UserId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public string Token { get; set; }

        public DateTime Expiration { get; set; }
    }
}
