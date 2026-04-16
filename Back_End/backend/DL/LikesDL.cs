using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backend.DL
{
    public static class LikesDL
    {
        // kaam: Adds a like to the Likes table
        public static bool AddLikeToDB(int postId, int userId)
        {
            string query = string.Format(
                "INSERT INTO Likes (post_id, user_id) VALUES ({0}, {1})",
                postId, userId);

            
            return DatabaseHelper.executeDML(query) > 0;
        }

        // kaam: Removes a like from the Likes table (for unlike)
        public static bool RemoveLikeFromDB(int postId, int userId)
        {
            string query = string.Format(
                "DELETE FROM Likes WHERE post_id = {0} AND user_id = {1}",
                postId, userId);

            
            return DatabaseHelper.executeDML(query) > 0;
        }

        // kaam: Checks if a user has liked a post
        public static bool DoesUserLikePostFromDB(int postId, int userId)
        {
            string query = string.Format(
                "SELECT 1 FROM Likes WHERE post_id = {0} AND user_id = {1}",
                postId, userId);

            DataTable dt = DatabaseHelper.getDataTable(query);
            return dt != null && dt.Rows.Count > 0;
        }

        // kaam: Gets the total count of likes for a post
        public static int GetLikeCountForPostFromDB(int postId)
        {
            string query = string.Format(
                "SELECT COUNT(*) FROM Likes WHERE post_id = {0}",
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
