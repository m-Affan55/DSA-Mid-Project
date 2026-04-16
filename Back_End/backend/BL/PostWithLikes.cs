using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backend.BL
{
    // Add this class inside backend.BL namespace
    public class PostWithLikes
    {
        public Post Post { get; set; }
        public int LikeCount { get; set; }

        public PostWithLikes(Post post, int likeCount)
        {
            Post = post;
            LikeCount = likeCount;
        }
    }
}
