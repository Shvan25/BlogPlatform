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
    public class TagService : ITagService
    {
        private readonly AppDbContext _context;

        public TagService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<TagDTO> GetTagByIdAsync(int id)
        {
            var tag = await _context.Tags.FindAsync(id);
            if (tag == null) return null;

            return MapToDTO(tag);
        }

        public async Task<List<TagDTO>> GetAllTagsAsync()
        {
            var tags = await _context.Tags.ToListAsync();
            return tags.Select(MapToDTO).ToList();
        }

        public async Task<TagDTO> CreateTagAsync(CreateTagDTO tagDto)
        {
            // Проверка на уникальность имени
            if (await _context.Tags.AnyAsync(t => t.Name == tagDto.Name))
                throw new ArgumentException("Tag name already exists");

            var tag = new Tag
            {
                Name = tagDto.Name,
                Slug = GenerateSlug(tagDto.Name),
                Description = tagDto.Description,
                CreatedAt = DateTime.UtcNow
            };

            _context.Tags.Add(tag);
            await _context.SaveChangesAsync();

            return MapToDTO(tag);
        }

        public async Task<TagDTO> UpdateTagAsync(int id, UpdateTagDTO tagDto)
        {
            var tag = await _context.Tags.FindAsync(id);
            if (tag == null) return null;

            if (!string.IsNullOrEmpty(tagDto.Name))
            {
                // Проверка на уникальность нового имени
                if (await _context.Tags.AnyAsync(t => t.Name == tagDto.Name && t.Id != id))
                    throw new ArgumentException("Tag name already exists");

                tag.Name = tagDto.Name;
                tag.Slug = GenerateSlug(tagDto.Name);
            }

            if (tagDto.Description != null)
                tag.Description = tagDto.Description;

            _context.Entry(tag).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return MapToDTO(tag);
        }

        public async Task<bool> DeleteTagAsync(int id)
        {
            var tag = await _context.Tags.FindAsync(id);
            if (tag == null) return false;

            _context.Tags.Remove(tag);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> TagExistsAsync(int id)
        {
            return await _context.Tags.AnyAsync(e => e.Id == id);
        }

        private string GenerateSlug(string name)
        {
            return name.ToLower()
                .Replace(" ", "-")
                .Replace(".", "")
                .Replace(",", "")
                .Replace("!", "")
                .Replace("?", "");
        }

        private TagDTO MapToDTO(Tag tag)
        {
            return new TagDTO
            {
                Id = tag.Id,
                Name = tag.Name,
                Slug = tag.Slug,
                Description = tag.Description,
                CreatedAt = tag.CreatedAt
            };
        }
    }
}