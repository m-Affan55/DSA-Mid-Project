using System;
using System.Data;

namespace backend.DL
{
    public class FriendRequestDL
    {
        
        public static bool PendingRequestExists(int fromUserId, int toUserId)
        {
            string query = $@"
                SELECT COUNT(1) FROM friend_requests 
                WHERE from_user_id = {fromUserId} 
                AND to_user_id = {toUserId} 
                AND status = 'pending'";

            object result = DatabaseHelper.ExecuteScalar(query);
            return Convert.ToInt32(result) > 0;
        }
        public static bool SendFriendRequest(int fromUserId, int toUserId)
        {
            string query = $@"
                INSERT INTO friend_requests (from_user_id, to_user_id, status, sent_at) 
                VALUES ({fromUserId}, {toUserId}, 'pending', NOW())";

            int rowsAffected = DatabaseHelper.executeDML(query);
            return rowsAffected > 0;
        }

        
        public static DataTable GetPendingRequests(int userId)
        {
            string query = $@"
        SELECT 
            fr.request_id,
            fr.from_user_id,
            fr.to_user_id,
            fr.status,
            u.username as from_username,
            u.bio,
            fr.sent_at
        FROM friend_requests fr
        INNER JOIN users u ON fr.from_user_id = u.user_id
        WHERE fr.to_user_id = {userId} 
        AND fr.status = 'pending'
        ORDER BY fr.sent_at DESC";

            Console.WriteLine($"DEBUG DL: Executing query for user {userId}");
            DataTable result = DatabaseHelper.getDataTable(query);
            Console.WriteLine($"DEBUG DL: Query returned {result.Rows.Count} rows");

            return result;
        }


        public static bool AcceptFriendRequest(int requestId, int fromUserId, int toUserId)
        {
            // Using transaction to ensure both operations succeed or fail together
            var queries = new System.Collections.Generic.List<string>
            {
                $@"UPDATE friend_requests 
                   SET status = 'accepted', responded_at = NOW() 
                   WHERE request_id = {requestId}",
                $@"INSERT INTO friends (user_id, friend_user_id, added_at) 
                   VALUES ({toUserId}, {fromUserId}, NOW())"
            };

            return DatabaseHelper.ExecuteTransaction(queries);
        }

        
        public static bool RejectFriendRequest(int requestId)
        {
            string query = $@"
                UPDATE friend_requests 
                SET status = 'rejected', responded_at = NOW() 
                WHERE request_id = {requestId}";

            int rowsAffected = DatabaseHelper.executeDML(query);
            return rowsAffected > 0;
        }

        
        public static int GetPendingRequestCount(int userId)
        {
            string query = $@"
                SELECT COUNT(*) FROM friend_requests 
                WHERE to_user_id = {userId} AND status = 'pending'";

            object result = DatabaseHelper.ExecuteScalar(query);
            return Convert.ToInt32(result);
        }
    }
}