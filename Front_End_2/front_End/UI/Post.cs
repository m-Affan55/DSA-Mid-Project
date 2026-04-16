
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

namespace front_End.UI
{
    public partial class Post : Form
    {

        private backend.DS.Stack<backend.BL.Post> _forwardPostsStack; 
        private backend.DS.Stack<backend.BL.Post> _backwardPostsStack;
        private backend.BL.Post _currentDisplayedPost;   



        
        private backend.DS.Stack<backend.BL.Post> _deletedPostsStack;
        private const int MAX_UNDO_COUNT = 5; 


        public Post()
        {
            InitializeComponent();

            
            
            _forwardPostsStack = new backend.DS.Stack<backend.BL.Post>(); 

            _backwardPostsStack = new backend.DS.Stack<backend.BL.Post>();

            _deletedPostsStack = new backend.DS.Stack<backend.BL.Post>(); 

            this.Load += Post_Load; 
                                    
            uC_SinglePost1.CommentPosted += UC_SinglePost1_CommentPosted;



            
            EnablePostNavigation(false); 
            ClearPostInputFields();   
            UpdateUndoButtonState(); 
        }


        private void UpdateUndoButtonState()
        {
            guna2Button7.Enabled = !_deletedPostsStack.IsEmpty; 
        }

        
        private void UC_SinglePost1_CommentPosted(object sender, string commentText)
        {
            
            if (_currentDisplayedPost != null)
            {
                
                uC_SinglePost1.FetchAndRefreshData();
            }
        }

        private void Post_Load(object sender, EventArgs e)
        {
            LoadUserPosts(); 
        }


        private void DisplayPostOnUI(backend.BL.Post post)
        {
            _currentDisplayedPost = post;

            if (post == null)
            {
                uC_SinglePost1.ClearPostData();
                
                uC_SinglePost1.ShowNoCommentsMessage(); 
                return;
            }

            
            uC_SinglePost1.PostId = post.PostId;
            uC_SinglePost1.Username = LoggedInUser.Username;
            uC_SinglePost1.Description = post.Description;
            uC_SinglePost1.Keyword = post.Keyword;
            uC_SinglePost1.Timestamp = post.CreatedAt;
            uC_SinglePost1.CurrentUserId = LoggedInUser.UserId ?? 0;
            uC_SinglePost1.LikesCount = 0;
            uC_SinglePost1.CommentsCount = 0;

            // Fetch and display the actual data from database
            uC_SinglePost1.FetchAndRefreshData();

            uC_SinglePost1.UpdateDisplay();
            // Call the new method on your UC_SinglePost instance
            uC_SinglePost1.HideNoCommentsMessage(); 
        }

        
        private void ClearPostInputFields()
        {
            Descriptionbox.Clear(); 
            keyword_Box.Clear();    
            
        }

        
        private void EnablePostNavigation(bool enable)
        {
            btnBack.Enabled = enable; 
            btnnext.Enabled = enable; 
        }

        
        private void LoadUserPosts()
        {
            _forwardPostsStack.Clear();
            _backwardPostsStack.Clear();   
            _currentDisplayedPost = null;  
            EnablePostNavigation(false);   
            ClearPostInputFields();        

            try
            {
                if (LoggedInUser.UserId == null || LoggedInUser.UserId <= 0)
                {
                    MessageBox.Show("No user is logged in to view posts.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    count_post.Text = "0 Posts Total";
                    
                    uC_SinglePost1.ShowNoCommentsMessage(); 
                    return;
                }

                List<backend.BL.Post> dbPosts = UserBL.GetUserPosts(LoggedInUser.UserId.Value);

                if (dbPosts != null && dbPosts.Count > 0)
                {
                    count_post.Text = $"{dbPosts.Count} Posts Total";

                    

                    for (int i = dbPosts.Count - 1; i >= 0; i--)
                    {
                        _forwardPostsStack.Push(dbPosts[i]);
                    }

                    
                    if (!_forwardPostsStack.IsEmpty) 
                    {
                        _currentDisplayedPost = _forwardPostsStack.Pop(); 
                        DisplayPostOnUI(_currentDisplayedPost);
                        _backwardPostsStack.Push(_currentDisplayedPost); 
                    }

                    
                }
                else
                {
                    count_post.Text = "0 Posts Total";
                    DisplayPostOnUI(null); 
                }
                UpdateNavigationButtonStates(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading posts: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
        private void Search_btn_Click(object sender, EventArgs e)
        {
            
        }


        private void btnnext_Click(object sender, EventArgs e)
        {
            
        }

        private void UpdateNavigationButtonStates()
        {
            btnBack.Enabled = (_backwardPostsStack.Count > 1);

            
            btnnext.Enabled = (!_forwardPostsStack.IsEmpty);
        }

        
        private void guna2Button7_Click(object sender, EventArgs e) 
        {
            string description = Descriptionbox.Text.Trim();
            string keyword = keyword_Box.Text.Trim();

            if (string.IsNullOrEmpty(description))
            {
                MessageBox.Show("Post description cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (LoggedInUser.UserId == null || LoggedInUser.UserId <= 0)
                {
                    MessageBox.Show("No user is logged in. Please log in first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                bool isPosted = UserBL.CreatePost(LoggedInUser.UserId.Value, description, string.IsNullOrEmpty(keyword) ? null : keyword);

                if (isPosted)
                {
                    MessageBox.Show("Post created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearPostInputFields();
                    LoadUserPosts(); 
                }
                else
                {
                    MessageBox.Show("Failed to create post. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (ArgumentException ex) 
            {
                MessageBox.Show(ex.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void guna2PictureBox9_Click(object sender, EventArgs e) 
        {
            _forwardPostsStack.Clear();    
            _backwardPostsStack.Clear();   
            _currentDisplayedPost = null;
            EnablePostNavigation(false);
            ClearPostInputFields();

            string searchKeyword = SearchPostToEdit.Text.Trim();
            if (string.IsNullOrEmpty(searchKeyword))
            {
                MessageBox.Show("Please fill in all fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }



            try
            {
                

                List<backend.BL.Post> matchingPosts = UserBL.GetPostsByKeyword(LoggedInUser.UserId.Value, searchKeyword);

                if (matchingPosts != null && matchingPosts.Count > 0)
                {
                    count_post.Text = $"{matchingPosts.Count} Posts Found";

                    
                    for (int i = matchingPosts.Count - 1; i >= 0; i--)
                    {
                        _forwardPostsStack.Push(matchingPosts[i]);
                    }

                    if (!_forwardPostsStack.IsEmpty)
                    {
                        _currentDisplayedPost = _forwardPostsStack.Pop();
                        DisplayPostOnUI(_currentDisplayedPost);
                        _backwardPostsStack.Push(_currentDisplayedPost);

                        // Ensure CurrentUserId is set for the displayed post
                        uC_SinglePost1.CurrentUserId = LoggedInUser.UserId ?? 0;
                        uC_SinglePost1.FetchAndRefreshData();
                    }
                }
                else
                {
                    
                    DisplayPostOnUI(null);
                }
                UpdateNavigationButtonStates();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching posts: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            Setach_btn_TextChanged(sender, e);
        }

        
        private void guna2TextBox2_TextChanged(object sender, EventArgs e) { }
        private void pnlContentArea_Paint(object sender, PaintEventArgs e) {  }
        private void guna2HtmlLabel3_Click(object sender, EventArgs e) {  }

        private void Setach_btn_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnnext_Click_1(object sender, EventArgs e)
        {
            if (!_forwardPostsStack.IsEmpty) // Check the forward stack
            {
                if (_currentDisplayedPost != null)
                {
                    _backwardPostsStack.Push(_currentDisplayedPost);
                }

                _currentDisplayedPost = _forwardPostsStack.Pop(); // Get the next post
                DisplayPostOnUI(_currentDisplayedPost);
            }
            else
            {
                MessageBox.Show("No more posts.", "End of Posts", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            UpdateNavigationButtonStates();
        }

        private void Edit_btn_Click_1(object sender, EventArgs e)
        {
            if (_currentDisplayedPost == null)
            {
                MessageBox.Show("No post is currently selected for editing.", "No Post Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string newDescription = Descriptionbox.Text.Trim();
            string newKeyword = keyword_Box.Text.Trim();

            if (string.IsNullOrEmpty(newDescription))
            {
                MessageBox.Show("Post description cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                bool descriptionChanged = newDescription != _currentDisplayedPost.Description;
                bool keywordChanged = (newKeyword ?? "") != (_currentDisplayedPost.Keyword ?? "");

                if (!descriptionChanged && !keywordChanged)
                {
                    MessageBox.Show("No changes detected. Edit the fields before clicking 'Edit'.", "No Changes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                
                bool isUpdated = UserBL.UpdatePost(
                    _currentDisplayedPost.PostId,
                    newDescription,
                    string.IsNullOrEmpty(newKeyword) ? null : newKeyword
                );

                if (isUpdated)
                {
                    MessageBox.Show("Post updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    _currentDisplayedPost.Description = newDescription;
                    _currentDisplayedPost.Keyword = string.IsNullOrEmpty(newKeyword) ? null : newKeyword;

                    DisplayPostOnUI(_currentDisplayedPost);

                    LoadUserPosts(); // Re-load all posts to refresh the stacks and display the updated post.
                }
                else
                {
                    MessageBox.Show("Failed to update post. Please try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred during update: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            if (_backwardPostsStack.Count > 1)
            {
                if (_currentDisplayedPost != null)
                {
                    _forwardPostsStack.Push(_currentDisplayedPost);
                }

                _currentDisplayedPost = _backwardPostsStack.Pop(); 
                DisplayPostOnUI(_currentDisplayedPost);
            }
            else if (_backwardPostsStack.Count == 1) 
            {
                MessageBox.Show("This is the first post.", "Start of Posts", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            UpdateNavigationButtonStates();
        }

        private void uC_SinglePost1_Load(object sender, EventArgs e)
        {

        }

        private void del_btn_Click(object sender, EventArgs e)
        {
            if (_currentDisplayedPost == null)
            {
                MessageBox.Show("No post is currently selected for deletion.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Are you sure you want to delete this post (ID: {_currentDisplayedPost.PostId})? You can undo this action.",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    
                    StorePostForUndo(_currentDisplayedPost);

                    
                    bool isDeleted = UserBL.DeletePost(_currentDisplayedPost.PostId);

                    if (isDeleted)
                    {
                        MessageBox.Show("Post deleted successfully! Use 'Undo Delete' to restore.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        LoadUserPosts();
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete post. Post may not exist or an error occurred.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        
                        if (!_deletedPostsStack.IsEmpty)
                            _deletedPostsStack.Pop();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An unexpected error occurred during deletion: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    
                    if (!_deletedPostsStack.IsEmpty)
                        _deletedPostsStack.Pop();
                }
                finally
                {
                    UpdateUndoButtonState(); 
                }
            }

        }
        
        private void StorePostForUndo(backend.BL.Post post)
        {

            if (_deletedPostsStack.Count >= MAX_UNDO_COUNT)
            {
                backend.DS.Stack<backend.BL.Post> tempStack = new backend.DS.Stack<backend.BL.Post>();

                // Pop all except the last one
                while (_deletedPostsStack.Count > MAX_UNDO_COUNT - 1)
                {
                    tempStack.Push(_deletedPostsStack.Pop());
                }

                // Clear temp stack (oldest posts are discarded)
                tempStack.Clear();
            }

            // Store the post for potential undo
            _deletedPostsStack.Push(post);
        }


        private void guna2Button7_Click_1(object sender, EventArgs e)
        {
            if (_deletedPostsStack.IsEmpty)
            {
                MessageBox.Show("No posts to undo.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                
                backend.BL.Post postToRestore = _deletedPostsStack.Pop();

                
                bool isRestored = UserBL.RestorePost(
                    postToRestore.PostId,
                    postToRestore.UserId,
                    postToRestore.Description,
                    postToRestore.Keyword,
                    postToRestore.CreatedAt
                );

                if (isRestored)
                {
                    MessageBox.Show("Post restored successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    // Refresh the posts display to show the restored post
                    LoadUserPosts();
                }
                else
                {
                    MessageBox.Show("Failed to restore post. It may have been permanently deleted.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    _deletedPostsStack.Push(postToRestore);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error restoring post: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                UpdateUndoButtonState(); 
            }
        }

        private void guna2Button6_Click(object sender, EventArgs e)
        {
            Trending t = new Trending();
            t.Show();
            this.Hide();
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            Post p = new Post();
            p.Show();
            this.Hide();
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            Feed_From feed = new Feed_From();
            feed.Show();
            this.Hide();
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            main f = new main();    
            f.Show();
            this.Hide();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            Profile profile = new Profile();
            profile.Show();
            this.Hide();
        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            Form1 f = new Form1();  
            f.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}