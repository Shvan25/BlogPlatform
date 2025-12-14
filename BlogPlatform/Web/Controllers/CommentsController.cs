using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using BlogPlatform.Business.Interfaces;
using BlogPlatform.Core.DTOs;

namespace BlogPlatform.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentsController : ControllerBase
    {
        private readonly ICommentService _commentService;

        public CommentsController(ICommentService commentService)
        {
            _commentService = commentService;
        }

        // GET: api/Comments
        [HttpGet]
        public async Task<IActionResult> GetAllComments()
        {
            var comments = await _commentService.GetAllCommentsAsync();
            return Ok(comments);
        }

        // GET: api/Comments/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCommentById(int id)
        {
            var comment = await _commentService.GetCommentByIdAsync(id);

            if (comment == null)
            {
                return NotFound(new { message = $"Comment with ID {id} not found" });
            }

            return Ok(comment);
        }

        // POST: api/Comments
        [HttpPost]
        public async Task<IActionResult> CreateComment([FromBody] CreateCommentDTO commentDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var createdComment = await _commentService.CreateCommentAsync(commentDto);
                return CreatedAtAction(nameof(GetCommentById), new { id = createdComment.Id }, createdComment);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An error occurred while creating the comment" });
            }
        }

        // PUT: api/Comments/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateComment(int id, [FromBody] UpdateCommentDTO commentDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (!await _commentService.CommentExistsAsync(id))
            {
                return NotFound(new { message = $"Comment with ID {id} not found" });
            }

            try
            {
                var updatedComment = await _commentService.UpdateCommentAsync(id, commentDto);
                return Ok(updatedComment);
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An error occurred while updating the comment" });
            }
        }

        // DELETE: api/Comments/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteComment(int id)
        {
            if (!await _commentService.CommentExistsAsync(id))
            {
                return NotFound(new { message = $"Comment with ID {id} not found" });
            }

            var result = await _commentService.DeleteCommentAsync(id);

            if (result)
            {
                return Ok(new { message = $"Comment with ID {id} deleted successfully" });
            }

            return StatusCode(500, new { message = "An error occurred while deleting the comment" });
        }
    }
}