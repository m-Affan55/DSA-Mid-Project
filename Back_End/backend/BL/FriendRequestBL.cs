using backend.BL.Models;
using backend.DL;
using backend;
using System;
using System.Collections.Generic;
using System.Data;

namespace backend.BL
{
    public class FriendRequestBL
    {
        // Get pending requests for current user
        public static List<FriendRequest> GetPendingRequests(int userId)
        {
            DataTable dt = FriendRequestDL.GetPendingRequests(userId);
            var requests = new List<FriendRequest>();

            foreach (DataRow row in dt.Rows)
            {
                requests.Add(new FriendRequest
                {
                    RequestId = Convert.ToInt32(row["request_id"]),
                    FromUserId = Convert.ToInt32(row["from_user_id"]),
                    FromUsername = row["from_username"].ToString(),
                    Bio = row["bio"] == DBNull.Value ? null : row["bio"].ToString(),
                    Status = "pending",
                    SentAt = Convert.ToDateTime(row["sent_at"])
                });
            }

            return requests;
        }

        // Accept friend request
        public static bool AcceptFriendRequest(int requestId, int fromUserId, int toUserId)
        {
            // Reload friends list after accepting
            var result = FriendRequestDL.AcceptFriendRequest(requestId, fromUserId, toUserId);
            if (result)
            {
                FriendBL.LoadFriends(toUserId); // Refresh friends list
            }
            return result;
        }

        // Reject friend request
        public static bool RejectFriendRequest(int requestId)
        {
            return FriendRequestDL.RejectFriendRequest(requestId);
        }

        // Get pending request count
        public static int GetPendingRequestCount(int userId)
        {
            return FriendRequestDL.GetPendingRequestCount(userId);
        }
    }
}