using server.Dto.Blog;
using server.Dto.Comment;
using server.Models;

namespace server.Mapper;

public static class BlogMapper
{
    public static BlogDto ToDto(this Blog blog)
    {
        return new BlogDto
        {
            BlogId = blog.BlogId,
            title = blog.title,
            text = blog.text,
            Comments = blog.Comments.Select(b=>new NewCommentDto
            {
                CommentId = b.CommentId,
                text = b.text,
                BlogId = b.BlogId
            }).ToList()
        };
    }

    public static Blog ToEntity(this CreateBlogDto blog,Guid userId)
    {
        return new Blog
        {
            title = blog.title,
            text = blog.text,
            userId = userId
        };
    }
}