using System;
using System.Data;

namespace backend.DL
{
    public class FriendDL
    {
        // Check if dosti already exists
        public static bool FriendshipExists(int user1Id, int user2Id)
        {
            string query = $@"
                SELECT COUNT(1) FROM friends 
                WHERE (user_id = {user1Id} AND friend_user_id = {user2Id}) 
                   OR (user_id = {user2Id} AND friend_user_id = {user1Id})";

            object result = DatabaseHelper.ExecuteScalar(query);
            return Convert.ToInt32(result) > 0;
        }

        // Add new Dosti
        public static bool AddFriendship(int user1Id, int user2Id)
        {
            string query = $@"
                INSERT INTO friends (user_id, friend_user_id, added_at) 
                VALUES ({user1Id}, {user2Id}, NOW())";

            int rowsAffected = DatabaseHelper.executeDML(query);
            return rowsAffected > 0;
        }

        // Remove Dosti Cutt off ho jao
        public static bool RemoveFriendship(int user1Id, int user2Id)
        {
            string query = $@"
                DELETE FROM friends 
                WHERE (user_id = {user1Id} AND friend_user_id = {user2Id}) 
                   OR (user_id = {user2Id} AND friend_user_id = {user1Id})";

            int rowsAffected = DatabaseHelper.executeDML(query);
            return rowsAffected > 0;
        }

        // saary friends nikalny k liy kr rhy id s.
        public static DataTable GetFriendsByUserId(int userId)
        {
            string query = $@"
        SELECT 
            f.friend_id as friendship_id,    
            f.friend_user_id as friend_id,
            u.username,
            u.bio,
            f.added_at as created_at
        FROM friends f
        INNER JOIN users u ON f.friend_user_id = u.user_id
        WHERE f.user_id = {userId}
        ORDER BY f.added_at DESC";

            return DatabaseHelper.getDataTable(query);
        }

        // Get users who are not friends with current user
        public static DataTable GetNonFriends(int currentUserId)
        {
            string query = $@"
                SELECT u.user_id, u.username, u.bio, u.created_at
                FROM users u
                WHERE u.user_id != {currentUserId}
                AND u.user_id NOT IN (
                    SELECT friend_user_id 
                    FROM friends 
                    WHERE user_id = {currentUserId}
                )
                AND u.user_id NOT IN (
                    SELECT to_user_id 
                    FROM friend_requests 
                    WHERE from_user_id = {currentUserId} AND status = 'pending'
                )
                ORDER BY u.username";

            return DatabaseHelper.getDataTable(query);
        }

        // Search non-dost by username
        public static DataTable SearchNonFriends(int currentUserId, string searchTerm)
        {
            string query = $@"
                SELECT u.user_id, u.username, u.bio, u.created_at
                FROM users u
                WHERE u.user_id != {currentUserId}
                AND u.username LIKE '%{searchTerm.Replace("'", "''")}%'
                AND u.user_id NOT IN (
                    SELECT friend_user_id 
                    FROM friends 
                    WHERE user_id = {currentUserId}
                )
                AND u.user_id NOT IN (
                    SELECT to_user_id 
                    FROM friend_requests 
                    WHERE from_user_id = {currentUserId} AND status = 'pending'
                )
                ORDER BY u.username";

            return DatabaseHelper.getDataTable(query);
        }

        // friends ka count ha bhai
        public static int GetFriendCount(int userId)
        {
            string query = $@"
                SELECT COUNT(*) FROM friends 
                WHERE user_id = {userId}";

            object result = DatabaseHelper.ExecuteScalar(query);
            return Convert.ToInt32(result);
        }

        public static DataTable GetAvailableUsersForFriendRequests(int currentUserId)
        {
            string query = $@"
        SELECT u.user_id, u.username, u.bio, u.created_at
        FROM users u
        WHERE u.user_id != {currentUserId}
        AND u.user_id IS NOT NULL
        AND u.user_id > 0  -- Ensure valid user IDs
        AND u.user_id NOT IN (
            SELECT friend_user_id 
            FROM friends 
            WHERE user_id = {currentUserId}
        )
        AND u.user_id NOT IN (
            SELECT to_user_id 
            FROM friend_requests 
            WHERE from_user_id = {currentUserId} AND status = 'pending'
        )
        AND u.user_id NOT IN (
            SELECT from_user_id 
            FROM friend_requests 
            WHERE to_user_id = {currentUserId} AND status = 'pending'
        )
        ORDER BY u.username";

            return DatabaseHelper.getDataTable(query);
        }

        // NEW: Search users available for friend requests (specifically for Friends form)
        public static DataTable SearchAvailableUsersForFriendRequests(int currentUserId, string searchTerm)
        {
            string query = $@"
        SELECT u.user_id, u.username, u.bio, u.created_at
        FROM users u
        WHERE u.user_id != {currentUserId}
        AND u.username LIKE '%{searchTerm.Replace("'", "''")}%'
        AND u.user_id NOT IN (
            SELECT friend_user_id 
            FROM friends 
            WHERE user_id = {currentUserId}
        )
        AND u.user_id NOT IN (
            SELECT to_user_id 
            FROM friend_requests 
            WHERE from_user_id = {currentUserId} AND status = 'pending'
        )
        AND u.user_id NOT IN (
            SELECT from_user_id 
            FROM friend_requests 
            WHERE to_user_id = {currentUserId} AND status = 'pending'
        )
        ORDER BY u.username";

            return DatabaseHelper.getDataTable(query);
        }
        // Add this method to FriendDL.cs
        public static bool UserExists(int userId)
        {
            string query = $@"
        SELECT COUNT(1) FROM users 
        WHERE user_id = {userId}";

            object result = DatabaseHelper.ExecuteScalar(query);
            return Convert.ToInt32(result) > 0;
        }


    }
}