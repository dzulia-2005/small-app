namespace server.Dto.Comment;

public class NewCommentDto
{
    public Guid CommentId {get;set;}
    public Guid BlogId {get;set;}
    public string text {get;set;} = "";
}