namespace phonebook_api.Application.DTOs.Auth
{
    public class AuthResponse
    {
        public string? Token { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}