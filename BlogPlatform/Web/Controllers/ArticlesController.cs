using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using BlogPlatform.Business.Interfaces;
using BlogPlatform.Core.DTOs;

namespace BlogPlatform.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArticlesController : ControllerBase
    {
        private readonly IArticleService _articleService;

        public ArticlesController(IArticleService articleService)
        {
            _articleService = articleService;
        }

        // GET: api/Articles
        [HttpGet]
        public async Task<IActionResult> GetAllArticles()
        {
            var articles = await _articleService.GetAllArticlesAsync();
            return Ok(articles);
        }

        // GET: api/Articles/author/5
        [HttpGet("author/{authorId}")]
        public async Task<IActionResult> GetArticlesByAuthor(int authorId)
        {
            var articles = await _articleService.GetArticlesByAuthorAsync(authorId);
            return Ok(articles);
        }

        // GET: api/Articles/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetArticleById(int id)
        {
            var article = await _articleService.GetArticleByIdAsync(id);

            if (article == null)
            {
                return NotFound(new { message = $"Article with ID {id} not found" });
            }

            return Ok(article);
        }

        // POST: api/Articles
        [HttpPost]
        public async Task<IActionResult> CreateArticle([FromBody] CreateArticleDTO articleDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var createdArticle = await _articleService.CreateArticleAsync(articleDto);
                return CreatedAtAction(nameof(GetArticleById), new { id = createdArticle.Id }, createdArticle);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An error occurred while creating the article" });
            }
        }

        // PUT: api/Articles/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateArticle(int id, [FromBody] UpdateArticleDTO articleDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (!await _articleService.ArticleExistsAsync(id))
            {
                return NotFound(new { message = $"Article with ID {id} not found" });
            }

            try
            {
                var updatedArticle = await _articleService.UpdateArticleAsync(id, articleDto);
                return Ok(updatedArticle);
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An error occurred while updating the article" });
            }
        }

        // DELETE: api/Articles/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteArticle(int id)
        {
            if (!await _articleService.ArticleExistsAsync(id))
            {
                return NotFound(new { message = $"Article with ID {id} not found" });
            }

            var result = await _articleService.DeleteArticleAsync(id);

            if (result)
            {
                return Ok(new { message = $"Article with ID {id} deleted successfully" });
            }

            return StatusCode(500, new { message = "An error occurred while deleting the article" });
        }
    }
}