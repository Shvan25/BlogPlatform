using BlogPlatform.Business.Interfaces;
using BlogPlatform.Core.DTOs;
using BlogPlatform.Core.Models;
using BlogPlatform.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BlogPlatform.Business.Services
{
    public class ArticleService : IArticleService
    {
        private readonly AppDbContext _context;

        public ArticleService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ArticleDTO> GetArticleByIdAsync(int id)
        {
            var article = await _context.Articles
                .Include(a => a.Author)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (article == null) return null;

            return MapToDTO(article);
        }

        public async Task<List<ArticleDTO>> GetAllArticlesAsync()
        {
            var articles = await _context.Articles
                .Include(a => a.Author)
                .ToListAsync();

            return articles.Select(MapToDTO).ToList();
        }

        public async Task<List<ArticleDTO>> GetArticlesByAuthorAsync(int authorId)
        {
            var articles = await _context.Articles
                .Include(a => a.Author)
                .Where(a => a.AuthorId == authorId)
                .ToListAsync();

            return articles.Select(MapToDTO).ToList();
        }

        public async Task<ArticleDTO> CreateArticleAsync(CreateArticleDTO articleDto)
        {
            // Проверка существования автора
            var author = await _context.Users.FindAsync(articleDto.AuthorId);
            if (author == null)
                throw new ArgumentException("Author not found");

            var article = new Article
            {
                Title = articleDto.Title,
                Slug = GenerateSlug(articleDto.Title),
                Content = articleDto.Content,
                Excerpt = articleDto.Excerpt,
                CoverImageUrl = articleDto.CoverImageUrl,
                IsPublished = articleDto.IsPublished,
                PublishedAt = articleDto.IsPublished ? DateTime.UtcNow : (DateTime?)null,
                AuthorId = articleDto.AuthorId,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Articles.Add(article);
            await _context.SaveChangesAsync();

            return MapToDTO(article);
        }

        public async Task<ArticleDTO> UpdateArticleAsync(int id, UpdateArticleDTO articleDto)
        {
            var article = await _context.Articles.FindAsync(id);
            if (article == null) return null;

            if (!string.IsNullOrEmpty(articleDto.Title))
            {
                article.Title = articleDto.Title;
                article.Slug = GenerateSlug(articleDto.Title);
            }

            if (!string.IsNullOrEmpty(articleDto.Content))
                article.Content = articleDto.Content;

            if (articleDto.Excerpt != null)
                article.Excerpt = articleDto.Excerpt;

            if (articleDto.CoverImageUrl != null)
                article.CoverImageUrl = articleDto.CoverImageUrl;

            if (articleDto.IsPublished.HasValue)
            {
                article.IsPublished = articleDto.IsPublished.Value;
                if (articleDto.IsPublished.Value && !article.PublishedAt.HasValue)
                    article.PublishedAt = DateTime.UtcNow;
            }

            article.UpdatedAt = DateTime.UtcNow;

            _context.Entry(article).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return MapToDTO(article);
        }

        public async Task<bool> DeleteArticleAsync(int id)
        {
            var article = await _context.Articles.FindAsync(id);
            if (article == null) return false;

            _context.Articles.Remove(article);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ArticleExistsAsync(int id)
        {
            return await _context.Articles.AnyAsync(e => e.Id == id);
        }

        private string GenerateSlug(string title)
        {
            return title.ToLower()
                .Replace(" ", "-")
                .Replace(".", "")
                .Replace(",", "")
                .Replace("!", "")
                .Replace("?", "");
        }

        private ArticleDTO MapToDTO(Article article)
        {
            return new ArticleDTO
            {
                Id = article.Id,
                Title = article.Title,
                Slug = article.Slug,
                Content = article.Content,
                Excerpt = article.Excerpt,
                CoverImageUrl = article.CoverImageUrl,
                IsPublished = article.IsPublished,
                PublishedAt = article.PublishedAt,
                ViewCount = article.ViewCount,
                AuthorId = article.AuthorId,
                CreatedAt = article.CreatedAt,
                UpdatedAt = article.UpdatedAt,
                AuthorName = article.Author?.FullName ?? article.Author?.Username
            };
        }
    }
}