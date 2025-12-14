using System.Collections.Generic;
using System.Threading.Tasks;
using BlogPlatform.Core.DTOs;

namespace BlogPlatform.Business.Interfaces
{
    public interface ITagService
    {
        Task<TagDTO> GetTagByIdAsync(int id);
        Task<List<TagDTO>> GetAllTagsAsync();
        Task<TagDTO> CreateTagAsync(CreateTagDTO tagDto);
        Task<TagDTO> UpdateTagAsync(int id, UpdateTagDTO tagDto);
        Task<bool> DeleteTagAsync(int id);
        Task<bool> TagExistsAsync(int id);
    }
}