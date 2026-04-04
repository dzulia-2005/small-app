namespace server.Models
{
    public class Blog
    {
        public Guid BlogId {get;set;}
        public string title {get;set;} = "";
        public string text {get;set;} = "";
        public User user { get; set; }
        public Guid userId { get; set; }
        public List<Comment> Comments {get;set;} = new();
    }
}