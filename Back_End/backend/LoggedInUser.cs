
using System;
using System.Runtime.CompilerServices;

namespace backend
{
    public static class LoggedInUser
    {
        public static string Username { get; private set; }
        public static int? UserId { get; private set; } 

        public static string password { get; private set; }

        public static void SetUser(int? userId, string username )
        {
            UserId = userId;
            Username = username;
            
        }
        public static void SetUserPassword(string username , string Password)
        {
            
            Username = username;
            password = Password;

        }

        public static string getPassword()
        {
            return password;
        }
        public static void Logout()
        {
            UserId = null; // Set to null instead of 0 for clarity when no user is logged in
            Username = null;
        }
    }
}