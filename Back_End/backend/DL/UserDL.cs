// backEnd/DL/UserDL.cs
using backend; // To access your DatabaseHelper and HashingHelper
using backend.BL;
using System;
using System.Collections.Generic;
using System.Data;

namespace backend.DL
{
    public class UserDL
    {
        public static object AuthenticateFromDB(string username, string hashedPassword)
        {
            
            string query = "SELECT user_id FROM users WHERE username = '{0}' AND password = '{1}'";
            query = string.Format(query, username, hashedPassword);

            object userId = DatabaseHelper.ExecuteScalar(query);
            return userId;
        }

        public static DataTable GetUserByIdFromDB(int userId)
        {
            string query = "SELECT username, bio, created_at FROM users WHERE user_id = {0}";
            query = string.Format(query, userId);
            return DatabaseHelper.getDataTable(query);
        }

        // Method to check if username already exists during registration
        public static bool DoesUsernameExist(string username)
        {
            string query = "SELECT COUNT(1) FROM users WHERE username = '{0}'";
            query = string.Format(query, username);
            object count = DatabaseHelper.ExecuteScalar(query);
            return Convert.ToInt32(count) > 0;
        }

        // Method to add a new user to the database
        public static bool AddUserToDB(string username, string passwordHash, string bio)
        {
            string insertQuery = "INSERT INTO users (username, password, bio, created_at) " +
                                 "VALUES ('{0}','{1}','{2}',NOW())"; 

            insertQuery = string.Format(insertQuery, username, passwordHash, bio);

            int rowsAffected = DatabaseHelper.executeDML(insertQuery);
            return rowsAffected > 0;
        }



        public static DataTable GetUserDetailsByIdFromDB(int userId)
        {
            string query = "SELECT username, password, bio FROM users WHERE user_id = {0}";
            query = string.Format(query, userId);
            return DatabaseHelper.getDataTable(query);
        }

        public static bool UpdateUserInDB(int userId, string newUsername, string newPasswordHash, string newBio)
        {
            List<string> updates = new List<string>();

            if (!string.IsNullOrWhiteSpace(newUsername))
            {
                updates.Add($"username = '{newUsername}'");
            }
            if (!string.IsNullOrWhiteSpace(newPasswordHash))
            {
                updates.Add($"password = '{newPasswordHash}'");
            }
            if (!string.IsNullOrWhiteSpace(newBio))
            {
                updates.Add($"bio = '{newBio}'");
            }

            if (updates.Count == 0)
            {
                // No fields to update
                return false;
            }

            string updateQuery = $"UPDATE users SET {string.Join(", ", updates)} WHERE user_id = {userId}";

            int rowsAffected = DatabaseHelper.executeDML(updateQuery);
            return rowsAffected > 0;
        }

        
        public static bool AddPostToDB(Post post)
        {
            string insertQuery = "INSERT INTO posts (user_id, description, keywords, timestamp) VALUES ({0}, '{1}', {2}, '{3}')";

            // Handle nullable keyword and escape description for SQL safety (basic escaping)
            string keywordValue = string.IsNullOrWhiteSpace(post.Keyword) ? "NULL" : $"'{post.Keyword.Replace("'", "''")}'";
            string escapedDescription = post.Description.Replace("'", "''");

            insertQuery = string.Format(insertQuery, post.UserId, escapedDescription, keywordValue, post.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"));

            int rowsAffected = DatabaseHelper.executeDML(insertQuery);
            return rowsAffected > 0;
        }




        public static DataTable GetPostsByUserIdFromDB(int userId)
        {
            string query = "SELECT post_id, user_id, description, keywords, timestamp FROM posts WHERE user_id = {0}";
            query = string.Format(query, userId); // Basic escaping
            return DatabaseHelper.getDataTable(query);
        }



        public static DataTable GetPostsByKeywordFromDB(int userId, string keyword)
        {
            string query = "SELECT post_id, user_id, description, keywords, timestamp FROM posts WHERE user_id = {0} AND keywords = '{1}'";
            query = string.Format(query, userId, keyword.Replace("'", "''")); // Basic escaping
            return DatabaseHelper.getDataTable(query);
        }
        public static DataTable GetAllPostsByKeywordFromDB( string keyword)
        {
            string query = "SELECT post_id, user_id, description, keywords, timestamp FROM posts WHERE keywords = '{0}'";
            query = string.Format(query, keyword.Replace("'", "''")); // Basic escaping
            return DatabaseHelper.getDataTable(query);
        }



        public static bool DeletePostFromDB(int postId)
        {
            
            string deleteQuery = $"DELETE FROM posts WHERE post_id = {postId}";


            int rowsAffected = DatabaseHelper.executeDML(deleteQuery);
            return rowsAffected > 0;
        }

        public static bool UpdatePostInDB(int postId, string newDescription, string newKeyword)
        {
            
            string escapedDescription = newDescription.Replace("'", "''");
            string keywordValue = string.IsNullOrWhiteSpace(newKeyword) ? "NULL" : $"'{newKeyword.Replace("'", "''")}'";

            
            string updateQuery = $"UPDATE posts SET description = '{escapedDescription}', keywords = {keywordValue}, timestamp = NOW() WHERE post_id = {postId}";

            
            int rowsAffected = DatabaseHelper.executeDML(updateQuery);
            return rowsAffected > 0;
        }

        public static DataTable GetAllPostsFromDB()
        {
            
            string query = "SELECT post_id, user_id, description, keywords, timestamp FROM posts ORDER BY timestamp ASC";
            return DatabaseHelper.getDataTable(query);
        }

        public static string GetUsernameByIdFromDB(int userId)
        {
            string query = $"SELECT username FROM users WHERE user_id = {userId}";
            object result = DatabaseHelper.ExecuteScalar(query);
            return result?.ToString();
        }


        // Method to restore a post to the database
        public static bool RestorePostToDB(Post post)
        {
           string insertQuery = "INSERT INTO posts (post_id, user_id, description, keywords, timestamp) VALUES ({0}, {1}, '{2}', {3}, '{4}')";

            
            string keywordValue = string.IsNullOrWhiteSpace(post.Keyword) ? "NULL" : $"'{post.Keyword.Replace("'", "''")}'";
            string escapedDescription = post.Description.Replace("'", "''");

            insertQuery = string.Format(insertQuery, post.PostId, post.UserId, escapedDescription, keywordValue, post.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss"));

            int rowsAffected = DatabaseHelper.executeDML(insertQuery);
            return rowsAffected > 0;
        }



    }
}