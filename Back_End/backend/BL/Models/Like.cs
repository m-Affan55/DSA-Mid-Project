using System;

namespace backend.BL.Models
{
    public class Like
    {
        public int LikeId { get; set; }
        public int PostId { get; set; }
        public int UserId { get; set; }
        public DateTime Timestamp { get; set; }
    }
}