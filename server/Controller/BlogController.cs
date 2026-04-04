using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using server.Dto.Blog;
using server.Extension;
using server.Interface;

namespace server.Controller;

[ApiController]
[Route("api/[controller]")]
public class BlogController:ControllerBase
{
    private readonly IBlogRepository _blogRepository;

    public BlogController(IBlogRepository blogRepository)
    {
        _blogRepository = blogRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllAsync()
    {
        var blogs = await _blogRepository.GetAllAsync();
        return Ok(blogs);
    }

    [HttpGet("getbyblogid/{blogId}")]
    public async Task<IActionResult> GetBlogById([FromRoute] Guid blogId)
    {
        var blog = await _blogRepository.GetByIdAsync(blogId);
        if (blog==null)
        {
            return NotFound();
        }
        
        return Ok(blog);
    }

    [HttpGet("getbyuserid/{userId}")]
    public async Task<IActionResult> GetBlogByUserId([FromRoute] Guid userId)
    {
        var blog = await _blogRepository.GetByUserIdAsync(userId);
        if (blog==null)
        {
            return NotFound();
        }

        return Ok(blog);
    }

    [Authorize]
    [HttpPost("create")]
    public async Task<IActionResult> CreateBlogAsync([FromBody] CreateBlogDto blogDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var userId = User.GetUserId();
        if (userId == null)
        {
            return Unauthorized();
        }
        var blog = await _blogRepository.CreateAsync(blogDto,userId);
        return Ok(blog);
    }

    [Authorize]
    [HttpPut("{blogId}/update")]
    public async Task<IActionResult> UpdateBlogAsync(
        [FromRoute] Guid blogId,
        [FromBody] UpdateBlogDto blogDto
        )
    {
        var userId = User.GetUserId();
        if (userId==null)
        {
            return Unauthorized();
        }
        var blog = await _blogRepository.UpdateAsync(blogId,blogDto,userId);
        if (blog==null)
        {
            return NotFound();
        }

        return Ok(blog);
    }
}