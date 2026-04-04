namespace server.Models
{
    public class Comment
    {
        public Guid CommentId {get;set;}
        public Blog Blog {get;set;}
        public Guid BlogId {get;set;}
        public string text {get;set;} = "";
        public User User { get; set; }
        public Guid UserId { get; set; }
    }
}