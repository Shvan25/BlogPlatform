using System;

namespace BlogPlatform.Core.DTOs
{
    public class TagDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Slug { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateTagDTO
    {
        public string Name { get; set; }
        public string Description { get; set; }
    }

    public class UpdateTagDTO
    {
        public string Name { get; set; }
        public string Description { get; set; }
    }
}