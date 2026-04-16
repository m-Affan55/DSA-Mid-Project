using backend.BL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using backend;
using MySqlConnector;

namespace backend.DL
{
    public class PostDL
    {
       
        public static int CountLikesForPost(int postId)
        {
            try
            {
                string query = $"SELECT COUNT(*) FROM likes WHERE post_id = {postId}";
                object result = DatabaseHelper.ExecuteScalar(query);
                return Convert.ToInt32(result);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in PostDL.CountLikesForPost for post {postId}: {ex.Message}");
                return 0;
            }
        }

        // Checks if a user has liked a specific post
        public static bool CheckIfUserLikedPost(int postId, int userId)
        {
            try
            {
                string query = $"SELECT COUNT(*) FROM likes WHERE post_id = {postId} AND user_id = {userId}";
                object result = DatabaseHelper.ExecuteScalar(query);
                return Convert.ToInt32(result) > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in PostDL.CheckIfUserLikedPost for post {postId} by user {userId}: {ex.Message}");
                return false;
            }
        }

        public static bool InsertLike(int postId, int userId)
        {
            try
            {
                
                if (CheckIfUserLikedPost(postId, userId))
                {
                    Console.WriteLine($"Like already exists for user {userId} on post {postId} - no action needed");
                    return true; // Consider it success since desired state is achieved
                }

                string query = "INSERT INTO likes (user_id, post_id) VALUES (@UserId, @PostId)";
                List<MySqlParameter> parameters = new List<MySqlParameter>
        {
            new MySqlParameter("@UserId", userId),
            new MySqlParameter("@PostId", postId)
        };

                int affectedRows = DatabaseHelper.ExecuteNonQuery(query, parameters);
                Console.WriteLine($"InsertLike: Inserted like for user {userId} on post {postId}, affectedRows: {affectedRows}");

                return affectedRows > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in PostDL.InsertLike for post {postId} by user {userId}: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                return false;
            }
        }

        // Deletes a like record
        public static bool DeleteLike(int postId, int userId)
        {
            string query = "DELETE FROM likes WHERE user_id = @UserId AND post_id = @PostId";

            List<MySqlParameter> parameters = new List<MySqlParameter>
    {
        new MySqlParameter("@UserId", userId),
        new MySqlParameter("@PostId", postId)
    };

            int affectedRows = DatabaseHelper.ExecuteNonQuery(query, parameters);
            return affectedRows > 0;
        }


        
        public static List<Post> GetAllPostsFromDB()
        {
            List<Post> posts = new List<Post>();
            try
            {
                string query = "SELECT post_id, user_id, description, keywords, timestamp FROM posts ";
                // Uses non-parameterized method since the query is static.
                DataTable dt = DatabaseHelper.getDataTable(query);

                foreach (DataRow row in dt.Rows)
                {
                    posts.Add(new Post(
                        Convert.ToInt32(row["post_id"]),
                        Convert.ToInt32(row["user_id"]),
                        row["description"].ToString(),
                        row["keywords"].ToString(),
                        Convert.ToDateTime(row["timestamp"])
                    ));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in PostDL.GetAllPostsFromDB: {ex.Message}");
            }
            return posts;
        }

        public static List<Post> GetPostsByKeywordFromDB(string keyword)
        {
            List<Post> posts = new List<Post>();
            try
            {
                string escapedKeyword = keyword.Replace("'", "''");

                // Constructing the query string
                string query = $"SELECT post_id, user_id, description, keywords, timestamp FROM posts WHERE keywords LIKE '%{escapedKeyword}%' ORDER BY timestamp DESC";

                DataTable dt = DatabaseHelper.getDataTable(query);

                foreach (DataRow row in dt.Rows)
                {
                    posts.Add(new Post(
                        Convert.ToInt32(row["post_id"]),
                        Convert.ToInt32(row["user_id"]),
                        row["description"].ToString(),
                        row["keywords"].ToString(),
                        Convert.ToDateTime(row["timestamp"])
                    ));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in PostDL.GetPostsByKeywordFromDB: {ex.Message}");
            }
            return posts;
        }




    }
}
