using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using BlogPlatform.Business.Interfaces;
using BlogPlatform.Core.DTOs;

namespace BlogPlatform.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TagsController : ControllerBase
    {
        private readonly ITagService _tagService;

        public TagsController(ITagService tagService)
        {
            _tagService = tagService;
        }

        // GET: api/Tags
        [HttpGet]
        public async Task<IActionResult> GetAllTags()
        {
            var tags = await _tagService.GetAllTagsAsync();
            return Ok(tags);
        }

        // GET: api/Tags/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTagById(int id)
        {
            var tag = await _tagService.GetTagByIdAsync(id);

            if (tag == null)
            {
                return NotFound(new { message = $"Tag with ID {id} not found" });
            }

            return Ok(tag);
        }

        // POST: api/Tags
        [HttpPost]
        public async Task<IActionResult> CreateTag([FromBody] CreateTagDTO tagDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var createdTag = await _tagService.CreateTagAsync(tagDto);
                return CreatedAtAction(nameof(GetTagById), new { id = createdTag.Id }, createdTag);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An error occurred while creating the tag" });
            }
        }

        // PUT: api/Tags/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTag(int id, [FromBody] UpdateTagDTO tagDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (!await _tagService.TagExistsAsync(id))
            {
                return NotFound(new { message = $"Tag with ID {id} not found" });
            }

            try
            {
                var updatedTag = await _tagService.UpdateTagAsync(id, tagDto);
                return Ok(updatedTag);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception)
            {
                return StatusCode(500, new { message = "An error occurred while updating the tag" });
            }
        }

        // DELETE: api/Tags/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTag(int id)
        {
            if (!await _tagService.TagExistsAsync(id))
            {
                return NotFound(new { message = $"Tag with ID {id} not found" });
            }

            var result = await _tagService.DeleteTagAsync(id);

            if (result)
            {
                return Ok(new { message = $"Tag with ID {id} deleted successfully" });
            }

            return StatusCode(500, new { message = "An error occurred while deleting the tag" });
        }
    }
}