using System;

namespace BlogPlatform.Core.DTOs
{
    public class RoleDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    public class AssignRoleDTO
    {
        public int UserId { get; set; }
        public int RoleId { get; set; }
    }
}