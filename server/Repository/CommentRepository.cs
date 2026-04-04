using Microsoft.EntityFrameworkCore;
using server.Data;
using server.Dto.Comment;
using server.Interface;
using server.Mapper;
using server.Models;

namespace server.Repository;

public class CommentRepository : ICommentRepository
{
    private readonly ApplicationDbContext _context;

    public CommentRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Comment>> GetAllCommentAsync(Guid blogId)
    {
        var comment = await _context.Comments.ToListAsync();
        return comment;
    }

    public async Task<Comment> GetCommentAsync(Guid commentId)
    {
        var comment = await _context.Comments.FirstOrDefaultAsync(x => x.CommentId == commentId);
        if (comment == null)
        {
            return null;
        }

        return comment;
    }

    public async Task<Comment> AddCommentAsync(CreateCommentDto createCommentDto,Guid userId)
    {
        var comment = createCommentDto.ToEntity(userId);
        _context.Comments.Add(comment);
        await _context.SaveChangesAsync();
        return comment;
    }

    public async Task<Comment> UpdateCommentAsync(UpdateCommentDto updateCommentDto,Guid userId)
    {
        var comment = updateCommentDto.ToEntityUpdate(userId);
        _context.Comments.Update(comment);
        await _context.SaveChangesAsync();
        return comment;
    }

    public async Task<Comment> DeleteCommentAsync(Guid Id,Guid userId)
    {
        var comment = await _context.Comments.FirstOrDefaultAsync(x => x.CommentId == Id && x.UserId == userId);
        _context.Comments.Remove(comment);
        await _context.SaveChangesAsync();
        return comment;
    }
        
}