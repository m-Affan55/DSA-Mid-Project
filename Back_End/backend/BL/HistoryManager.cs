using System;
using System.Collections.Generic;
using backend.DL; // For calling LikesDL
using backend.BL.Models; // For using HistoryAction

namespace backend.BL
{
    public static class HistoryManager
    {
        // The Stack: required for the "Undo like" feature (Module 4)
        private static Stack<HistoryAction> actionStack = new Stack<HistoryAction>();

        // Pushes a new action (LIKE or UNLIKE) onto the stack
        public static void PushAction(int userId, int postId, string actionType)
        {
            var action = new HistoryAction
            {
                UserId = userId,
                PostId = postId,
                ActionType = actionType,
                Timestamp = DateTime.Now
            };
            actionStack.Push(action);
            Console.WriteLine($"History: Pushed {actionType} for Post {postId}"); // For debugging
        }

        // Executes the Undo logic for the last action
        // Called by the Undo button
        public static bool UndoLastAction()
        {
            if (actionStack.Count > 0)
            {
                HistoryAction action = actionStack.Pop();
                bool success = false;

                // Reverse the database operation
                if (action.ActionType == "LIKE")
                {
                    // Reversing a LIKE is UNLIKING (deleting the record)
                    success = PostDL.DeleteLike(action.PostId, action.UserId);
                }
                else if (action.ActionType == "UNLIKE")
                {
                    // Reversing an UNLIKE is LIKING (inserting the record)
                    success = PostDL.InsertLike(action.PostId, action.UserId);
                }
                //  Add case for "COMMENT" undo here when you implement comments

                if (!success)
                {
                    // If reversal failed (e.g., DB error), push it back to the stack 
                    actionStack.Push(action);
                }
                return success;
            }
            return false; // Nothing to undo
        }
    }
}