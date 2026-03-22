
using TiendaAlmacenMVC.DTOs;

namespace TiendaAlmacenMVC.Services
{
    public interface IArticleService
    {
        Task<IEnumerable<ArticleDto>> GetAllAsync();
        Task<ArticleDto> GetByIdAsync(int id);
        Task CreateAsync(ArticleDto dto);
        Task UpdateAsync(int id, ArticleDto dto);
        Task DeleteAsync(int id);
    }
}
