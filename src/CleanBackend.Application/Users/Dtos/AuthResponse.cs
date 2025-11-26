namespace CleanBackend.Application.Users.Dtos;

public class AuthResponse
{
    public int UserId { get; set; }
    public string Token { get; set; } = "";
}