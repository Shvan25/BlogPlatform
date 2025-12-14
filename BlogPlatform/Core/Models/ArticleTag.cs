using System;

namespace BlogPlatform.Core.Models
{
    public class ArticleTag
    {
        public int ArticleId { get; set; }
        public int TagId { get; set; }
        public DateTime CreatedAt { get; set; }

        // Навигационные свойства
        public Article Article { get; set; }
        public Tag Tag { get; set; }
    }
}