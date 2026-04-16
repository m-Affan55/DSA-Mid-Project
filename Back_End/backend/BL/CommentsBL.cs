using backend.DL;
using backend.BL.Models;
using System.Collections.Generic;
using System.Data;
using System;

namespace backend.BL
{
    public static class CommentsBL
    {
        // Simple call to DL to post a new comment
        public static bool PostComment(int postId, int userId, string commentText)
        {
            return CommentsDL.AddCommentToDB(postId, userId, commentText);
        }

        // Retrieves comments, and enriches them with the author's username
        public static List<Comment> GetCommentsWithUsernames(int postId)
        {
            DataTable dt = CommentsDL.GetCommentsForPostFromDB(postId);
            List<Comment> comments = new List<Comment>();

            if (dt != null)
            {
                foreach (DataRow row in dt.Rows)
                {
                    int userId = Convert.ToInt32(row["user_id"]);

                    // Fetch Username from UserBL
                    string username = UserBL.GetUsernameById(userId);

                    comments.Add(new Comment
                    {
                        CommentId = Convert.ToInt32(row["comment_id"]),
                        PostId = postId,
                        UserId = userId,
                        Username = username,
                        CommentText = row["comment_text"].ToString(),
                        Timestamp = Convert.ToDateTime(row["timestamp"])
                    });
                }
            }
            return comments;
        }

        public static int GetCommentCount(int postId)
        {
            return CommentsDL.GetCommentCountForPostFromDB(postId);
        }
    }
}