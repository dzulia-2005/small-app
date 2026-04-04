
using System.ComponentModel.DataAnnotations;

namespace server.Dto.Blog;

public class UpdateBlogDto
{
    [Required]
    public string title {get;set;}
    [Required]
    public string text {get;set;}
}