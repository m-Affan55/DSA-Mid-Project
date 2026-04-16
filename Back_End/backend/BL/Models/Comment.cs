using System;

namespace backend.BL.Models
{
    public class Comment
    {
        public int CommentId { get; set; }
        public int PostId { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; } // For UI display (fetched via UserBL)
        public string CommentText { get; set; }
        public DateTime Timestamp { get; set; }
    }
}