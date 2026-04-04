namespace server.Dto.Auth;

public class NewUserDto
{
    public string? accessToken { get; set; }
    public string? refreshToken { get; set; }
}