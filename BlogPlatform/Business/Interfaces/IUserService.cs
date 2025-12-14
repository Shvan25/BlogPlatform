using System.Collections.Generic;
using System.Threading.Tasks;
using BlogPlatform.Core.DTOs;

namespace BlogPlatform.Business.Interfaces
{
    public interface IUserService
    {
        Task<UserDTO> GetUserByIdAsync(int id);
        Task<UserDTO> GetUserByUsernameAsync(string username);
        Task<UserDTO> GetUserByEmailAsync(string email);
        Task<List<UserDTO>> GetAllUsersAsync();
        Task<UserDTO> CreateUserAsync(CreateUserDTO userDto);
        Task<UserDTO> UpdateUserAsync(int id, UpdateUserDTO userDto);
        Task<bool> DeleteUserAsync(int id);
        Task<bool> UserExistsAsync(int id);
        Task<bool> AuthenticateAsync(string username, string password);
        Task<List<string>> GetUserRolesAsync(int userId);
        Task<bool> AssignRoleAsync(int userId, int roleId);
    }
}