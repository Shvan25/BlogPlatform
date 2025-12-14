using System;
using System.Collections.Generic;

namespace BlogPlatform.Core.Models
{
    public class Comment
    {
        public int Id { get; set; }
        public string Content { get; set; }
        public bool IsApproved { get; set; } = false;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Внешние ключи
        public int ArticleId { get; set; }
        public int UserId { get; set; }
        public int? ParentId { get; set; }

        // Навигационные свойства
        public Article Article { get; set; }
        public User User { get; set; }
        public Comment Parent { get; set; }
        public ICollection<Comment> Replies { get; set; }
    }
}