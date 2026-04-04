using server.Dto.Blog;
using server.Models;

namespace server.Interface;

public interface IBlogRepository
{
    Task<List<BlogDto>> GetAllAsync();
    Task<BlogDto> GetByIdAsync(Guid id);
    Task<List<BlogDto>> GetByUserIdAsync(Guid userId);
    Task<Blog> CreateAsync(CreateBlogDto blogDto,Guid userId);
    Task<Blog> UpdateAsync(Guid id,UpdateBlogDto updateBlogDto,Guid userId);
    Task DeleteAsync(Guid id);
}