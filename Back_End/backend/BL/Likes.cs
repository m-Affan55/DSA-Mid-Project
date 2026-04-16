using backend.DL;
using System;

namespace backend.BL
{
    public static class LikesBL
    {
        // Toggles the like status and records the action for undo
        public static bool ToggleLike(int postId, int userId)
        {
            bool isLiked = LikesDL.DoesUserLikePostFromDB(postId, userId);

            if (isLiked)
            {
                // Action: Unlike
                if (LikesDL.RemoveLikeFromDB(postId, userId))
                {
                    HistoryManager.PushAction(userId, postId, "UNLIKE");
                    return false; // Not liked anymore
                }
            }
            else
            {
                // Action: Like
                if (LikesDL.AddLikeToDB(postId, userId))
                {
                    HistoryManager.PushAction(userId, postId, "LIKE");
                    return true; // Now liked
                }
            }
            return isLiked; // Return the previous status if DB operation failed
        }

        public static int GetLikeCount(int postId)
        {
            return LikesDL.GetLikeCountForPostFromDB(postId);
        }

        public static bool HasUserLiked(int postId, int userId)
        {
            return LikesDL.DoesUserLikePostFromDB(postId, userId);
        }
    }
}