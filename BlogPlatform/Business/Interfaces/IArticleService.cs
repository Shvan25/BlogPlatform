using System.Collections.Generic;
using System.Threading.Tasks;
using BlogPlatform.Core.DTOs;

namespace BlogPlatform.Business.Interfaces
{
    public interface IArticleService
    {
        Task<ArticleDTO> GetArticleByIdAsync(int id);
        Task<List<ArticleDTO>> GetAllArticlesAsync();
        Task<List<ArticleDTO>> GetArticlesByAuthorAsync(int authorId);
        Task<ArticleDTO> CreateArticleAsync(CreateArticleDTO articleDto);
        Task<ArticleDTO> UpdateArticleAsync(int id, UpdateArticleDTO articleDto);
        Task<bool> DeleteArticleAsync(int id);
        Task<bool> ArticleExistsAsync(int id);
    }
}