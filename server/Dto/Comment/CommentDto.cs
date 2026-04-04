namespace server.Dto.Comment;

public class CommentDto
{
    public Guid CommentId {get;set;}
    public Guid BlogId {get;set;}
    public Guid UserId { get; set; }
    public string text {get;set;}
}