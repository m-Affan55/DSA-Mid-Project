// front_End/UI/Feed_From.cs

using backend;
using backend.BL;
using backend.DS;
using front_End;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static backend.BL.Post;


namespace front_End.UI
{
    public partial class Feed_From : Form
    {
        private Dequeue<backend.BL.Post> _feedDequeue;
        private backend.BL.Post _currentDisplayedPost;
        private bool _isSearching = false; 
        
        private backend.DS.Stack<backend.BL.HistoryItem> _historyStack = new backend.DS.Stack<backend.BL.HistoryItem>();
        private int _currentUserId; 
        public Feed_From()
        {
            InitializeComponent();
            _feedDequeue = new Dequeue<backend.BL.Post>();
            this.Load += Feed_Form_Load;
            uC_SinglePost1.PostLiked += UC_SinglePost1_PostLiked;


            
            _currentUserId = LoggedInUser.UserId ?? 1; 

        }

        private void Feed_Form_Load(object sender, EventArgs e)
        {
            LoadAllPosts(); 
        }

        private void UpdateNavigationButtonStates()
        {
            if (_feedDequeue.Count > 0 || _currentDisplayedPost != null)
            {
                btnnext.Enabled = true;
                back_btn.Enabled = true;
            }
            else
            {
                btnnext.Enabled = false;
                back_btn.Enabled = false;
            }
        }

        private void DisplayPostOnUI(backend.BL.Post post)
        {
            
            uC_SinglePost1.ClearPostData();

            _currentDisplayedPost = post;

            if (post == null)
            {
                uC_SinglePost1.ShowNoCommentsMessage();
                return;
            }

            
            uC_SinglePost1.PostId = post.PostId;
            uC_SinglePost1.Username = UserBL.GetUsernameById(post.UserId);
            uC_SinglePost1.Description = post.Description;
            uC_SinglePost1.Keyword = post.Keyword;
            uC_SinglePost1.Timestamp = post.CreatedAt;
            uC_SinglePost1.CurrentUserId = _currentUserId;

            Console.WriteLine($"Displaying Post {post.PostId} for User {_currentUserId}");


            uC_SinglePost1.FetchAndRefreshData();

            uC_SinglePost1.HideNoCommentsMessage();
        }
        private void UC_SinglePost1_PostLiked(object sender, EventArgs e)
        {
            UC_SinglePost postControl = sender as UC_SinglePost;
            if (postControl == null || !postControl.PostId.HasValue) return;

            int postId = postControl.PostId.Value;
            bool newIsLikedState = postControl.IsLiked; 

            try
            {
                
                backend.BL.Post.ToggleLike(postId, _currentUserId, newIsLikedState);

                
                HistoryItem historyItem = new HistoryItem
                {
                    ActionType = newIsLikedState ? HistoryActionType.Like : HistoryActionType.Unlike,
                    PostId = postId,
                    UserId = _currentUserId
                };
                _historyStack.Push(historyItem);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating like status: {ex.Message}. Reverting action.", "Like Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                
                postControl.LikesCount = newIsLikedState ? postControl.LikesCount - 1 : postControl.LikesCount + 1;
                postControl.IsLiked = !newIsLikedState; 
                postControl.UpdateDisplay();
            }
        }




        private void LoadPostsIntoFeed(List<backend.BL.Post> postsToLoad)
        {
            _feedDequeue.Clear();
            _currentDisplayedPost = null;
            bool post_status = false;

            try
            {
                if (postsToLoad != null && postsToLoad.Count > 0)
                {
                    foreach (var post in postsToLoad)
                    {
                        _feedDequeue.AddBack(post);
                    }

                    // Display the very first post (from the front of the Dequeue).
                    _currentDisplayedPost = _feedDequeue.RemoveFront();
                    DisplayPostOnUI(_currentDisplayedPost);
                }
                else
                {
                    DisplayPostOnUI(null);
                    if (_isSearching)
                    {
                        MessageBox.Show("No posts found for the given keyword.", "Search Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        
                        post_status = true;
                        if (post_status)
                        {
                           LoadAllPosts();
                        }
                    }
                    else
                    {
                        MessageBox.Show("No posts available in the feed.", "Empty Feed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading posts: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                UpdateNavigationButtonStates();
            }
        }

        private void LoadAllPosts()
        {
            _isSearching = false; 
            List<backend.BL.Post> allPosts = UserBL.GetAllPosts();
            LoadPostsIntoFeed(allPosts);
        }

        
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearchKeyword.Text.Trim(); 

            if (string.IsNullOrEmpty(keyword))
            {
                MessageBox.Show("Please enter a keyword to search.", "Search Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LoadAllPosts(); // Reload the full feed if search box is empty
                return;
            }

            _isSearching = true; 
            List<backend.BL.Post> searchResults = UserBL.GetPostsByKeyword(keyword);
            LoadPostsIntoFeed(searchResults);

            txtSearchKeyword.Text = string.Empty;
        }
        
        private void btnnext_Click(object sender, EventArgs e)
        {
            
            if (_currentDisplayedPost != null)
            {
                _feedDequeue.AddBack(_currentDisplayedPost);
                _currentDisplayedPost = _feedDequeue.RemoveFront();
                DisplayPostOnUI(_currentDisplayedPost);
            }
            else if (!_feedDequeue.IsEmpty())
            {
                _currentDisplayedPost = _feedDequeue.RemoveFront();
                DisplayPostOnUI(_currentDisplayedPost);
            }
            else
            {
                MessageBox.Show("No more posts in the feed.", "End of Feed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _currentDisplayedPost = null;
                DisplayPostOnUI(null);
                
            }
            UpdateNavigationButtonStates();
        }

        
        private void back_btn_Click(object sender, EventArgs e)
        {
            if (_currentDisplayedPost != null)
            {
                _feedDequeue.AddFront(_currentDisplayedPost);
                _currentDisplayedPost = _feedDequeue.RemoveBack();
                DisplayPostOnUI(_currentDisplayedPost);
            }
            else if (!_feedDequeue.IsEmpty())
            {
                _currentDisplayedPost = _feedDequeue.RemoveBack();
                DisplayPostOnUI(_currentDisplayedPost);
            }
            else
            {
                MessageBox.Show("No posts to navigate back to.", "Start of Feed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _currentDisplayedPost = null;
                DisplayPostOnUI(null);
            }
            UpdateNavigationButtonStates();
        }

        private void pnLContentArea_Paint(object sender, PaintEventArgs e) { }
        private void uC_SinglePost1_Load(object sender, EventArgs e) { }
        
        private void guna2PictureBox7_Click(object sender, EventArgs e) { } 
        private void guna2Button6_Click(object sender, EventArgs e)
        {
            Trending t = new Trending();
            t.Show();
            this.Hide();
        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            Form1 f = new Form1();
            f.Show();
            this.Hide();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            Profile profile = new Profile();
            profile.Show();
            this.Hide();
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            Post post = new Post();
            post.Show();
            this.Hide();
        }




        private void pnlContentArea_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void uC_SinglePost1_Load_1(object sender, EventArgs e)
        {

        }

        private void guna2Button7_Click(object sender, EventArgs e)
        {
            bool success = HistoryManager.UndoLastAction(); 

            if (success)
            {
                if (_currentDisplayedPost != null)
                {
                    
                    DisplayPostOnUI(_currentDisplayedPost);
                }
                
            }
            else
            {
                MessageBox.Show("No actions to undo or undo failed.", "Undo Failed");
            }
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            main m = new main();
            m.Show(); 
            this.Hide();    
        }
    }
}