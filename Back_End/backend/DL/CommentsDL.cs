using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backend.DL
{
    public static class CommentsDL
    {
        
        private static string Escape(string input)
        {

            return input.Replace("'", "''");
        }

        // Inserts a new comment into the Comments table
        public static bool AddCommentToDB(int postId, int userId, string commentText)
        {
            string escapedComment = Escape(commentText);

            
            string query = string.Format(
                "INSERT INTO Comments (post_id, user_id, comment_text, timestamp) VALUES ({0}, {1}, '{2}', NOW())",
                postId, userId, escapedComment);

            
            return DatabaseHelper.executeDML(query) > 0;
        }

        // kaam: Retrieves all comments for a post
        public static DataTable GetCommentsForPostFromDB(int postId)
        {
            string query = string.Format(
                "SELECT comment_id, user_id, comment_text, timestamp FROM Comments WHERE post_id = {0} ORDER BY timestamp ASC",
                postId);

            return DatabaseHelper.getDataTable(query);
        }

        // kaam: Gets the count of comments for a post
        public static int GetCommentCountForPostFromDB(int postId)
        {
            string query = string.Format(
                "SELECT COUNT(*) FROM Comments WHERE post_id = {0}",
                postId);

            DataTable dt = DatabaseHelper.getDataTable(query);
            if (dt != null && dt.Rows.Count > 0 && dt.Rows[0][0] != DBNull.Value)
            {
                return Convert.ToInt32(dt.Rows[0][0]);
            }
            return 0;
        }
    }
}
