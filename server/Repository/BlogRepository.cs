using Microsoft.EntityFrameworkCore;
using server.Data;
using server.Dto.Blog;
using server.Interface;
using server.Mapper;
using server.Models;

namespace server.Repository;

public class BlogRepository : IBlogRepository
{
    private readonly ApplicationDbContext _context;

    public BlogRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<BlogDto>> GetAllAsync()
    {
        var blogs = await _context.Blogs.ToListAsync();
        return blogs.Select(b => b.ToDto()).ToList();
    }

    public async Task<BlogDto> GetByIdAsync(Guid id)
    {
        var blogs = await _context.Blogs.FirstOrDefaultAsync(x => x.BlogId == id);
        if (blogs == null)
        {
            return null;
        }

        return blogs.ToDto();
    }

    public async Task<List<BlogDto>> GetByUserIdAsync(Guid userId)
    {
        var blogs = await _context.Blogs.Where(x => x.userId == userId).ToListAsync();
        return blogs.Select(x => x.ToDto()).ToList();
    }

    public async Task<Blog> CreateAsync(CreateBlogDto blogDto,Guid userId)
    {
        var blog = blogDto.ToEntity(userId);
        await _context.Blogs.AddAsync(blog);
        await _context.SaveChangesAsync();

        return blog;
    }

    public async Task<Blog> UpdateAsync(Guid id,UpdateBlogDto updateBlogDto,Guid userId)
    {
        var blog = await  _context.Blogs.FirstOrDefaultAsync(x=>x.BlogId == id);
        if (blog==null)
        {
            return null;
        }

        blog.title = updateBlogDto.title;
        blog.text = updateBlogDto.text;
        blog.userId = userId;
        
        await _context.SaveChangesAsync();
        return blog;
    }

    public async Task DeleteAsync(Guid id)
    {
        var blog = await _context.Blogs.FirstOrDefaultAsync(x => x.BlogId == id);
        _context.Blogs.Remove(blog);
        await _context.SaveChangesAsync();
    }
}