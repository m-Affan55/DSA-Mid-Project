using backend.BL.Models;
using backend.BL.Models.backend.Models;
using backend.DL;
using backend.DS;

using System;
using System.Collections.Generic;
using System.Data;

namespace backend.BL
{
    public class FriendBL
    {
        private static backend.DS.LinkedList<Friend> _friendsList = new backend.DS.LinkedList<Friend>();

        // Load friends into linked list
        public static void LoadFriends(int userId)
        {
            _friendsList.Clear();
            DataTable dt = FriendDL.GetFriendsByUserId(userId);

            foreach (DataRow row in dt.Rows)
            {
                var friend = new Friend
                {
                    FriendshipId = Convert.ToInt32(row["friendship_id"]), // Now using the correct alias
                    User1Id = userId,
                    User2Id = Convert.ToInt32(row["friend_id"]), // This gets the friend_user_id
                    Username = row["username"].ToString(),
                    Bio = row["bio"] == DBNull.Value ? null : row["bio"].ToString(),
                    CreatedAt = Convert.ToDateTime(row["created_at"])
                };
                _friendsList.AddLast(friend);
            }
        }

        // Get all friends from linked list
        public static List<Friend> GetFriends(int userId)
        {
            LoadFriends(userId); // Refresh from database
            var friends = new List<Friend>();

            for (int i = 0; i < _friendsList.Count; i++)
            {
                friends.Add(_friendsList.GetAt(i));
            }

            return friends;
        }

        // Get non-friends for sending requests
        public static List<User> GetNonFriends(int currentUserId)
        {
            DataTable dt = FriendDL.GetNonFriends(currentUserId);
            return ConvertDataTableToUserList(dt);
        }

        // Search non-friends
        public static List<User> SearchNonFriends(int currentUserId, string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return GetNonFriends(currentUserId);

            DataTable dt = FriendDL.SearchNonFriends(currentUserId, searchTerm);
            return ConvertDataTableToUserList(dt);
        }

        // Send friend request
        // Send friend request
        public static bool SendFriendRequest(int fromUserId, int toUserId)
        {
            // Validate that both users exist
            if (!FriendDL.UserExists(fromUserId))
                throw new ArgumentException("Your user account does not exist.");

            if (!FriendDL.UserExists(toUserId))
                throw new ArgumentException("The target user does not exist.");

            if (fromUserId == toUserId)
                throw new ArgumentException("Cannot send friend request to yourself.");

            if (FriendDL.FriendshipExists(fromUserId, toUserId))
                throw new ArgumentException("You are already friends with this user.");

            if (FriendRequestDL.PendingRequestExists(fromUserId, toUserId))
                throw new ArgumentException("Friend request already sent.");

            return FriendRequestDL.SendFriendRequest(fromUserId, toUserId);
        }

        // Get friend count
        public static int GetFriendCount(int userId)
        {
            return FriendDL.GetFriendCount(userId);
        }

        // Remove friend
        public static bool RemoveFriend(int user1Id, int user2Id)
        {
            return FriendDL.RemoveFriendship(user1Id, user2Id);
        }

        // Helper method to convert DataTable to User list
        private static List<User> ConvertDataTableToUserList(DataTable dt)
        {
            var users = new List<User>();
            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    users.Add(new User
                    {
                        UserId = Convert.ToInt32(row["user_id"]),
                        Username = row["username"].ToString(),
                        Bio = row["bio"] == DBNull.Value ? null : row["bio"].ToString(),
                        CreatedAt = row["created_at"].ToString()
                    });
                }
            }
            return users;
        }

        // NEW: Get available users for sending friend requests (specifically for Friends form)
        public static List<User> GetAvailableUsersForFriendRequests(int currentUserId)
        {
            DataTable dt = FriendDL.GetAvailableUsersForFriendRequests(currentUserId);
            return ConvertDataTableToUserList(dt);
        }

        // NEW: Search available users for friend requests (specifically for Friends form)
        public static List<User> SearchAvailableUsersForFriendRequests(int currentUserId, string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return GetAvailableUsersForFriendRequests(currentUserId);

            DataTable dt = FriendDL.SearchAvailableUsersForFriendRequests(currentUserId, searchTerm);
            return ConvertDataTableToUserList(dt);
        }

    }
}