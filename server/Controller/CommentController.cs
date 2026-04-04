using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using server.Dto.Comment;
using server.Extension;
using server.Interface;

namespace server.Controller;

[ApiController]
[Route("comments/[controller]")]
public class CommentController:ControllerBase
{
    private readonly ICommentRepository _commentRepository;

    public CommentController(ICommentRepository commentRepository)
    {
        _commentRepository = commentRepository;
    }

    [HttpGet("{blogId:guid}/comments")]
    public async Task<IActionResult> GetAllComments([FromRoute] Guid blogId)
    {
        var comments = await _commentRepository.GetAllCommentAsync(blogId);
        return Ok(comments);
    }

    [HttpGet("{commentId:guid}/comment")]
    public async Task<IActionResult> GetCommentById([FromRoute] Guid commentId)
    {
        var comment = await _commentRepository.GetCommentAsync(commentId);
        return Ok(comment);
    }

    [Authorize]
    [HttpPost("create-comment")]
    public async Task<IActionResult> CreateComment([FromBody] CreateCommentDto createCommentDto)
    {
        var userId = User.GetUserId();
        var comment = await _commentRepository.AddCommentAsync(createCommentDto,userId);
        return Ok(comment);
    }

    [Authorize]
    [HttpPut("update-comment/{commentId:guid}")]
    public async Task<IActionResult> UpdateComment([FromBody] UpdateCommentDto updateCommentDto)
    {
        var userId = User.GetUserId();
        var updateComment =await _commentRepository.UpdateCommentAsync(updateCommentDto, userId);
        return Ok(updateComment);
    }

    [Authorize]
    [HttpDelete("delete-comment/{commentId:guid}")]
    public async Task<IActionResult> DeleteComment([FromRoute] Guid commentId)
    {
        var userId = User.GetUserId();
        var comment =await _commentRepository.DeleteCommentAsync(commentId,userId);
        return Ok(comment);
    }
}