using server.Dto.Comment;
using server.Models;

namespace server.Mapper;

public static class CommentMapper
{
    public static CommentDto ToDto(this Comment comment)
    {
        return new CommentDto
        {
            text = comment.text,
            CommentId = comment.CommentId,
            BlogId = comment.BlogId,
            UserId = comment.UserId
        };
    }

    public static Comment ToEntity(this CreateCommentDto createCommentDto,Guid UserId)
    {
        return new Comment
        {
            text = createCommentDto.text,
            UserId = UserId,
            BlogId = createCommentDto.BlogId
        };
    }

    public static Comment ToEntityUpdate(this UpdateCommentDto updateCommentDto,Guid UserId)
    {
        return new Comment
        {
            text = updateCommentDto.text,
            UserId = UserId,
        };
    }
}