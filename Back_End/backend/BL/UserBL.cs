
using backend;    
using backend.DL; 
using backend.DS;
using System;
using System.Collections.Generic;
using System.Data;

namespace backend.BL
{
    public class UserBL 
    {
        
        public static object AuthenticateUser(string username, string password)
        {
            // 1. Basic input validation (Business Rule)
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                // Can throw an exception or return null/false, depending on desired error handling
                throw new ArgumentException("Username and password cannot be empty.");
            }

            // 2. Hash the provided password
            string hashedPassword = HashingHelper.HashPassword(password);

            // 3. Call the Data Layer to authenticate
            return UserDL.AuthenticateFromDB(username, hashedPassword);
        }

        // For registration: Add a new user
        public static bool RegisterUser(string username, string password, string bio)
        {
            // 1. Business rules for registration
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentException("Username and password are required for registration.");
            }
            if (UserDL.DoesUsernameExist(username))
            {
                throw new ArgumentException("Username already exists. Please choose a different one.");
            }
            // Add other password strength rules here if desired, similar to friend's SetPassword

            // 2. Hash the password
            string hashedPassword = HashingHelper.HashPassword(password);

            // 3. Call Data Layer to add the user
            return UserDL.AddUserToDB(username, hashedPassword, bio);
        }

        
        public static DataTable GetCurrentUserProfile(int userId)
        {
            if (userId <= 0)
            {
                throw new ArgumentException("Invalid User ID.");
            }
            return UserDL.GetUserDetailsByIdFromDB(userId);
        }

        // Method to update user profile
        public static bool UpdateUserProfile(int userId, string newUsername, string newPassword, string newBio)
        {
            if (userId <= 0)
            {
                throw new ArgumentException("Invalid User ID.");
            }

            string hashedPassword = null;
            if (!string.IsNullOrWhiteSpace(newPassword))
            {
                hashedPassword = HashingHelper.HashPassword(newPassword);
            }

            
            if (!string.IsNullOrWhiteSpace(newUsername) && !newUsername.Equals(LoggedInUser.Username, StringComparison.OrdinalIgnoreCase))
            {
                if (UserDL.DoesUsernameExist(newUsername))
                {
                    throw new ArgumentException("This username is already taken. Please choose another.");
                }
            }

            return UserDL.UpdateUserInDB(userId, newUsername, hashedPassword, newBio);
        }

        




        // new: Static Queue for managing incoming posts 
        // This queue will hold Post objects before they are processed/saved.
        private static backend.DS.Queue<Post> _postQueue = new backend.DS.Queue<Post>();


        // ab Modifing: Method to create a new post (using the queue)
        public static bool CreatePost(int userId, string description, string keyword)
        {
            if (userId <= 0)
            {
                throw new ArgumentException("Invalid User ID for posting.");
            }
            if (string.IsNullOrWhiteSpace(description))
            {
                throw new ArgumentException("Post description cannot be empty.");
            }

            // 1. Create a Post object
            Post newPost = new Post(userId, description, keyword);

            // 2. Add the post to your custom queue
            _postQueue.Enqueue(newPost);
            Console.WriteLine($"Post Enqueued: {newPost.Description}"); // debugging k liy lagaya ha!

            Post postToSave = _postQueue.Dequeue();// i am not dequeing i am just accessing top
            Console.WriteLine($"Post Dequeued for saving: {postToSave.Description}"); // For debugging

            // 4. Save to the Data Layer
            bool isSavedToDb = UserDL.AddPostToDB(postToSave);

            if (isSavedToDb)
            {
            }
            else
            {
                // db k liy ha
                Console.WriteLine($"Failed to save post to DB: {postToSave.Description}");
            }
            return isSavedToDb;
        }

        public static List<Post> GetUserPosts(int userId)
        {
            if (userId <= 0)
            {
                throw new ArgumentException("Invalid User ID to retrieve posts.");
            }
            DataTable dt = UserDL.GetPostsByUserIdFromDB(userId);
            return ConvertDataTableToPostList(dt);
        }


        private static List<Post> ConvertDataTableToPostList(DataTable dt)
        {
            List<Post> posts = new List<Post>();
            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    
                    posts.Add(new Post(
                        Convert.ToInt32(row["post_id"]),
                        Convert.ToInt32(row["user_id"]),
                        row["description"].ToString(),
                        row["keywords"] == DBNull.Value ? null : row["keywords"].ToString(),
                        Convert.ToDateTime(row["timestamp"])
                    ));
                }
            }
            return posts;
        }
        public static List<Post> GetPostsByKeyword(int userId, string keyword)
        {
            if (userId <= 0)
            {
                throw new ArgumentException("Invalid User ID to search posts.");
            }
            if (string.IsNullOrWhiteSpace(keyword))
            {
                throw new ArgumentException("Keyword cannot be empty for search.");
            }
            DataTable dt = UserDL.GetPostsByKeywordFromDB(userId, keyword);
            return ConvertDataTableToPostList(dt);
        }

        public static bool UpdatePost(int postId, string newDescription, string newKeyword)
        {
            if (postId <= 0)
            {
                throw new ArgumentException("Invalid Post ID for update.");
            }

            if (string.IsNullOrWhiteSpace(newDescription))
            {
                throw new ArgumentException("Post description cannot be empty during update.");
            }

            
            return backend.DL.UserDL.UpdatePostInDB(postId, newDescription, newKeyword);
        }

        public static bool DeletePost(int postId)
        {
            if (postId <= 0)
            {
                throw new ArgumentException("Invalid Post ID for deletion.");
            }

            // Call the Data Layer to perform the deletion
            return backend.DL.UserDL.DeletePostFromDB(postId);
        }

        public static List<Post> GetAllPosts()
        {
            List<Post> posts = new List<Post>();
            DataTable dt = backend.DL.UserDL.GetAllPostsFromDB(); // Call the DL method

            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    posts.Add(new Post
                    {
                        PostId = Convert.ToInt32(row["post_id"]),
                        UserId = Convert.ToInt32(row["user_id"]),
                        Description = row["description"].ToString(),
                        Keyword = row["keywords"] == DBNull.Value ? null : row["keywords"].ToString(),
                        CreatedAt = Convert.ToDateTime(row["timestamp"])
                    });
                }
            }
            return posts;
        }

        // --- NEW/CORRECTED: GetUsernameById method ---
        /// <summary>
        /// Gets the username for a given user ID.
        /// </summary>
        /// <param name = "userId" > The ID of the user.</param>
        /// <returns>The username, or null if the user doesn't exist.</returns>
        public static string GetUsernameById(int userId)
        {
            if (userId <= 0)
            {
                return null;
            }
            return backend.DL.UserDL.GetUsernameByIdFromDB(userId);
        }

        public static List<Post> GetPostsByKeyword(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return new List<Post>(); 
            }

            DataTable dt = backend.DL.UserDL.GetAllPostsByKeywordFromDB(keyword); 
            return ConvertDataTableToPostList(dt);
        }

        
        public static bool RestorePost(int postId, int userId, string description, string keyword, DateTime createdAt)
        {
            if (postId <= 0 || userId <= 0)
            {
                throw new ArgumentException("Invalid Post ID or User ID for restoration.");
            }

            if (string.IsNullOrWhiteSpace(description))
            {
                throw new ArgumentException("Post description cannot be empty during restoration.");
            }

            Post postToRestore = new Post(postId, userId, description, keyword, createdAt);

            return UserDL.RestorePostToDB(postToRestore);
        }



    }
}