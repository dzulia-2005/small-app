using server.Dto.Comment;
using server.Models;

namespace server.Interface;

public interface ICommentRepository
{
    Task<List<Comment>> GetAllCommentAsync(Guid blogId);
    Task<Comment> GetCommentAsync(Guid commentId);
    Task<Comment> AddCommentAsync(CreateCommentDto createCommentDto,Guid userId);
    Task<Comment> UpdateCommentAsync(UpdateCommentDto updateCommentDto,Guid userId);
    Task<Comment> DeleteCommentAsync(Guid Id,Guid userId);
}