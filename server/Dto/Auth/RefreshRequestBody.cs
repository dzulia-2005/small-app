namespace server.Dto.Auth;

public class RefreshRequestBody
{
    public string accessToken { get; set; }
    public string refreshToken { get; set; }
}