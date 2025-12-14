using System;

namespace BlogPlatform.Core.DTOs
{
    public class CommentDTO
    {
        public int Id { get; set; }
        public string Content { get; set; }
        public bool IsApproved { get; set; }
        public int ArticleId { get; set; }
        public int UserId { get; set; }
        public int? ParentId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string UserName { get; set; }
        public string ArticleTitle { get; set; }
    }

    public class CreateCommentDTO
    {
        public string Content { get; set; }
        public int ArticleId { get; set; }
        public int UserId { get; set; }
        public int? ParentId { get; set; }
    }

    public class UpdateCommentDTO
    {
        public string Content { get; set; }
        public bool? IsApproved { get; set; }
    }
}