namespace server.Dto.Comment;

public class CreateCommentDto
{
    public string text {get;set;}
    public Guid BlogId {get;set;}
    public Guid UserId { get; set; }
}