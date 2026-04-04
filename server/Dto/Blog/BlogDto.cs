using server.Dto.Comment;
using server.Models;

namespace server.Dto.Blog;

public class BlogDto
{
    public Guid BlogId {get;set;}
    public string title {get;set;} 
    public string text {get;set;} 
    public Guid userId { get; set; }
    public List<NewCommentDto> Comments {get;set;} = new();
    public List<User> Users {get;set;} = new();
}