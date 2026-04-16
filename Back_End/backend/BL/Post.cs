using backend.DL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backend.BL
{
    public class Post
    {
        // Properties of a Post
        public int PostId { get; set; } // Nullable as it's assigned by DB on insert
        public int UserId { get; set; }
        public string Description { get; set; }
        public string Keyword { get; set; } // Nullable
        public DateTime CreatedAt { get; set; } // Automatically set by DB or application
        public int LikesCount { get; set; } // Derived/calculated, not stored directly in Post object usually
        public int CommentsCount { get; set; } // Derived/calculated

        // Constructor for creating a new post (before it has a PostId from the DB)
        public Post(int userId, string description, string keyword)
        {
            UserId = userId;
            Description = description;
            Keyword = keyword;
            CreatedAt = DateTime.Now; // Set creation time when object is created
        }

        public Post() { }

        // Constructor for retrieving a post from the database
        public Post(int postId, int userId, string description, string keyword, DateTime createdAt)
        {
            PostId = postId;
            UserId = userId;
            Description = description;
            Keyword = keyword;
            CreatedAt = createdAt;
        }

        // Override ToString for easy debugging (optional but good practice)
        public override string ToString()
        {
            return $"PostId: {PostId}, User: {UserId}, Desc: {Description.Substring(0, Math.Min(Description.Length, 20))}..., Keyword: {Keyword ?? "N/A"}, Created: {CreatedAt}";
        }
        
            // --- Post retrieval BL methods ---
            public static List<Post> GetAllPosts()
            {
                return PostDL.GetAllPostsFromDB();
            }

            public static List<Post> GetPostsByKeyword(string keyword)
            {
                return PostDL.GetPostsByKeywordFromDB(keyword);
            }

            // --- NEW: Like-related Business Logic methods ---

            public static int GetPostLikesCount(int postId)
            {
                return PostDL.CountLikesForPost(postId);
            }

            public static bool IsPostLikedByUser(int postId, int userId)
            {
                return PostDL.CheckIfUserLikedPost(postId, userId);
            }

        public static bool ToggleLike(int postId, int userId, bool currentlyLiked)
        {
            Console.WriteLine($"=== TOGGLE LIKE CALLED ===");
            Console.WriteLine($"postId: {postId}, userId: {userId}, currentlyLiked: {currentlyLiked}");

            bool success = false;

            // If currently liked, we want to UNLIKE means delete
            // If currently NOT liked, we want to LIKE yani k insert
            if (currentlyLiked)
            {
                Console.WriteLine($"User {userId} wants to UNLIKE post {postId}");
                success = PostDL.DeleteLike(postId, userId);

                if (success)
                {
                    Console.WriteLine($"Successfully UNLIKED post {postId}");
                    HistoryManager.PushAction(userId, postId, "UNLIKE");
                }
                else
                {
                    Console.WriteLine($"Failed to UNLIKE post {postId}");
                }
            }
            else
            {
                Console.WriteLine($"User {userId} wants to LIKE post {postId}");
                success = PostDL.InsertLike(postId, userId);

                if (success)
                {
                    Console.WriteLine($"Successfully LIKED post {postId}");
                    HistoryManager.PushAction(userId, postId, "LIKE");
                }
                else
                {
                    Console.WriteLine($"Failed to LIKE post {postId}");
                }
            }

            return success;
        }


        public static List<Post> GetTrendingPosts()
        {
            List<Post> allPosts = GetAllPosts();

            // Step 2: Create List<PostWithLikes> with like counts
            List<PostWithLikes> postsWithLikes = new List<PostWithLikes>();

            foreach (var post in allPosts)
            {
                int likeCount = GetPostLikesCount(post.PostId);
                postsWithLikes.Add(new PostWithLikes(post, likeCount));
            }

            // Step 3: Apply custom sorting algorithm (Bubble Sort krty hn)
            // Sort by like count (descending), then by timestamp (descending)
            BubbleSortTrendingPosts(postsWithLikes);

            // Step 4: Extract sorted posts
            List<Post> sortedPosts = new List<Post>();
            foreach (var postWithLikes in postsWithLikes)
            {
                sortedPosts.Add(postWithLikes.Post);
            }

            return sortedPosts;
        }

        public static void BubbleSortTrendingPosts(List<PostWithLikes> posts)
        {
            int n = posts.Count;
            bool swapped;

            for (int i = 0; i < n - 1; i++)
            {
                swapped = false;
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (ShouldSwap(posts[j], posts[j + 1]))
                    {
                        PostWithLikes temp = posts[j];
                        posts[j] = posts[j + 1];
                        posts[j + 1] = temp;
                        swapped = true;
                    }
                }

                // If no swapping array sort hi h yni
                if (!swapped)
                    break;
            }
        }

        private static bool ShouldSwap(PostWithLikes current, PostWithLikes next)
        {
            // Primary sorting: Like count (descending)
            if (current.LikeCount < next.LikeCount)
                return true;

            // If like counts are equal, sort by timestamp (newer first)
            if (current.LikeCount == next.LikeCount &&
                current.Post.CreatedAt < next.Post.CreatedAt)
                return true;

            return false;
        }




    }
}
