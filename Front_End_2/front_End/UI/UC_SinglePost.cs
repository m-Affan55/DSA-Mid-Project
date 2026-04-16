using backend.BL;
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
    public partial class UC_SinglePost : UserControl
    {

        // --- Public Properties to set from the parent form ---
        public int? PostId { get; set; }
        public string Username { get; set; }
        public string Description { get; set; }
        public string Keyword { get; set; } // Nullable keyword
        public DateTime? Timestamp { get; set; } // Nullable DateTime
        public int LikesCount { get; set; } = 0; // Default to 0, will be fetched later
        public int CommentsCount { get; set; } = 0; // Default to 0, will be fetched later

        public int CurrentUserId { get; set; } // Required to check like status

        // Private fields for state, fetched from DB
        private int _likesCount = 0;
        private int _commentsCount = 0;
        private bool _isLikedByCurrentUser = false;

        // A constant for the assumed liked icon name in your resources
        private const string LIKED_ICON_NAME = "red_heart"; // !!! ASSUMPTION: Change if your liked icon image has a different name in Resources






        // Add this field to store comments
        private List<backend.BL.Models.Comment> _comments = new List<backend.BL.Models.Comment>();

        // ... your existing methods ...

        // --- Comment-Related Methods ---

        // Method to load and display comments
        public void LoadComments()
        {
            if (!PostId.HasValue) return;

            try
            {
                // Fetch comments from database
                _comments = backend.BL.CommentsBL.GetCommentsWithUsernames(PostId.Value);
                _commentsCount = _comments.Count;

                // Update comments count label
                cmnt_lbl.Text = _commentsCount.ToString();

                // Display comments in the panel
                DisplayComments();

                // Update comment visibility
                if (_commentsCount > 0)
                {
                    HideNoCommentsMessage();
                }
                else
                {
                    ShowNoCommentsMessage();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading comments: {ex.Message}");
                ShowNoCommentsMessage();
            }
        }

        // Method to display comments in the panel
        private void DisplayComments()
        {
            // Clear existing comments (except the "no comments" label)
            foreach (Control control in guna2Panel6.Controls)
            {
                if (control != show_comments)
                    control.Dispose();
            }

            guna2Panel6.Controls.Clear();
            guna2Panel6.Controls.Add(show_comments);

            if (_commentsCount == 0)
            {
                show_comments.Text = "No Comments be the First";
                show_comments.Visible = true;
                return;
            }

            // Hide the "no comments" label
            show_comments.Visible = false;

            int yPosition = 10;
            foreach (var comment in _comments)
            {
                var commentControl = CreateCommentControl(comment, yPosition);
                guna2Panel6.Controls.Add(commentControl);
                yPosition += commentControl.Height + 5; // Add spacing between comments
            }
        }

        // Method to create individual comment controls
        private Control CreateCommentControl(backend.BL.Models.Comment comment, int yPosition)
        {
            var panel = new Guna.UI2.WinForms.Guna2Panel();
            panel.Size = new Size(430, 60);
            panel.Location = new Point(10, yPosition);
            panel.FillColor = Color.White;
            panel.BorderColor = Color.LightGray;
            panel.BorderThickness = 1;
            panel.BorderRadius = 8;
            panel.Margin = new Padding(0, 0, 0, 5);

            // Username label
            var usernameLabel = new Guna.UI2.WinForms.Guna2HtmlLabel();
            usernameLabel.Location = new Point(10, 8);
            usernameLabel.Size = new Size(200, 20);
            usernameLabel.Text = comment.Username;
            usernameLabel.Font = new Font("Times New Roman", 9F, FontStyle.Bold);
            usernameLabel.ForeColor = Color.FromArgb(64, 64, 64);
            panel.Controls.Add(usernameLabel);

            // Timestamp label
            var timeLabel = new Guna.UI2.WinForms.Guna2HtmlLabel();
            timeLabel.Location = new Point(220, 8);
            timeLabel.Size = new Size(200, 20);
            timeLabel.Text = comment.Timestamp.ToString("MMM dd, yyyy HH:mm");
            timeLabel.Font = new Font("Times New Roman", 8F);
            timeLabel.ForeColor = Color.Gray;
            timeLabel.TextAlignment = ContentAlignment.TopRight;
            panel.Controls.Add(timeLabel);

            // Comment text label
            var commentLabel = new Guna.UI2.WinForms.Guna2HtmlLabel();
            commentLabel.Location = new Point(10, 30);
            commentLabel.Size = new Size(410, 25);
            commentLabel.Text = comment.CommentText;
            commentLabel.Font = new Font("Times New Roman", 9F);
            commentLabel.ForeColor = Color.Black;
            commentLabel.AutoSize = false;
            commentLabel.MaximumSize = new Size(410, 0);
            panel.Controls.Add(commentLabel);

            // Auto-size panel based on comment text height
            var textHeight = TextRenderer.MeasureText(comment.CommentText,
                commentLabel.Font, new Size(410, 0), TextFormatFlags.WordBreak).Height;
            commentLabel.Height = Math.Max(25, textHeight);
            panel.Height = commentLabel.Bottom + 10;

            return panel;
        }

        // Method to post a new comment
        private void PostComment(string commentText)
        {
            if (!PostId.HasValue || string.IsNullOrWhiteSpace(commentText))
            {
                MessageBox.Show("Please enter a comment.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                bool success = backend.BL.CommentsBL.PostComment(PostId.Value, CurrentUserId, commentText);

                if (success)
                {
                    // Clear comment box
                    comment_box.Text = "";

                    // Reload comments to show the new one
                    LoadComments();

                    // Update comments count
                    _commentsCount = backend.BL.CommentsBL.GetCommentCount(PostId.Value);
                    cmnt_lbl.Text = _commentsCount.ToString();

                    // Trigger event for parent form (if needed for history)
                    CommentPosted?.Invoke(this, commentText);

                    Console.WriteLine($"Comment posted successfully on post {PostId.Value}");
                }
                else
                {
                    MessageBox.Show("Failed to post comment.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error posting comment: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


















        public UC_SinglePost()
        {



            InitializeComponent();
            // --- Add these lines ---
            this.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            this.SetStyle(ControlStyles.UserPaint, true);
            this.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            this.BackColor = Color.Transparent; // Set the UserControl's background to transparent
                                                // -----------------------

            // CRUCIAL: Hook up the like icon click event here
            // Assuming your PictureBox is named 'like_icon' in the designer
            //this.like_icon.Click += new EventHandler(this.like_icon_Click);

        }

        // --- Master Method to Load Post Data (NEW) ---
        // The parent form (Feed_Form) will use this method to set the core post data
        public void SetPostData(backend.BL.Post post, int currentUserId)
        {
            if (post == null || post.PostId == 0)
            {
                ClearPostData();
                return;
            }

            // 1. Set post identity and user
            PostId = post.PostId;
            CurrentUserId = currentUserId;

            // 2. Set static post content
            this.Username = UserBL.GetUsernameById(post.UserId);
            this.Description = post.Description;
            this.Keyword = post.Keyword;
            this.Timestamp = post.CreatedAt;

            // 3. Fetch all dynamic data and refresh UI
            FetchAndRefreshData();
        }

        // --- Method to fetch DB data and update UI (CRUCIAL FIX) ---
        // This is called after initial load AND after any like/unlike action.
        // Update your FetchAndRefreshData method to include comments
        public void FetchAndRefreshData()
        {
            if (!PostId.HasValue)
            {
                Console.WriteLine("FetchAndRefreshData: No PostId");
                return;
            }

            int postId = PostId.Value;

            Console.WriteLine($"=== FETCHING FRESH DATA FOR POST {postId} ===");

            // Fetch current state from BL
            _likesCount = backend.BL.Post.GetPostLikesCount(postId);
            _isLikedByCurrentUser = backend.BL.Post.IsPostLikedByUser(postId, CurrentUserId);
            _commentsCount = backend.BL.CommentsBL.GetCommentCount(postId);

            Console.WriteLine($"Post {postId}: Total Likes = {_likesCount}, IsLikedByUser = {_isLikedByCurrentUser}, Comments = {_commentsCount}");

            // Load and display comments
            LoadComments();

            // Update the display based on the new state
            UpdateDisplay();
        }


        private void guna2HtmlLabel3_Click(object sender, EventArgs e)
        {

        }

        // --- Method to update the display based on the properties ---
        // UC_SinglePost.cs - Replace your existing UpdateDisplay() method entirely with this

        // --- Method to clear the display (when no post is selected) ---

        private void post_cmnt_Click(object sender, EventArgs e)
        {
            PostComment(comment_box.Text.Trim());
        }

        private void timestamp_Click(object sender, EventArgs e)
        {

        }

        private void guna2Panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void show_comments_Click(object sender, EventArgs e)
        {

        }
        // NEW: Method to show "No comments" message
        public void ShowNoCommentsMessage()
        {
            // Ensure show_comments is not null (though it should be initialized by InitializeComponent)
            if (show_comments != null)
            {
                show_comments.Text = "No comments be the first";
                show_comments.Visible = true;
            }
        }
        // NEW: Method to hide "No comments" message
        public void HideNoCommentsMessage()
        {
            if (show_comments != null)
            {
                show_comments.Visible = false;
            }
        }

        // You might also want a way to directly set comments text if needed,
        // though `UpdateDisplay` probably handles the main post comments count.
        // Example:
        public void SetCommentsDisplayText(string text)
        {
            if (show_comments != null)
            {
                show_comments.Text = text;
                show_comments.Visible = !string.IsNullOrEmpty(text); // Show if text, hide if empty
            }
        }

        private void like_icon_Click(object sender, EventArgs e)
        {
            Console.WriteLine($"=== LIKE CLICK START ===");
            Console.WriteLine($"PostId: {PostId}, CurrentUserId: {CurrentUserId}");

            if (!PostId.HasValue || CurrentUserId == 0)
            {
                Console.WriteLine("ERROR: Missing PostId or CurrentUserId");
                MessageBox.Show("PostId or UserId not set properly!");
                return;
            }

            // Get the CURRENT state from our local field (which was set by FetchAndRefreshData)
            bool currentState = _isLikedByCurrentUser;
            bool desiredState = !currentState; // We want the opposite of current state

            Console.WriteLine($"Current state: {currentState}, Desired state: {desiredState}");

            // Call ToggleLike with CURRENT state (so it knows what action to take)
            bool success = backend.BL.Post.ToggleLike(PostId.Value, CurrentUserId, currentState);

            Console.WriteLine($"ToggleLike result: {success}");

            if (success)
            {
                // Update our local state to reflect the change
                _isLikedByCurrentUser = desiredState;

                // IMPORTANT: Refresh ALL data from database to get updated like count
                FetchAndRefreshData();

                Console.WriteLine($"Action completed successfully. New state: {_isLikedByCurrentUser}");
            }
            else
            {
                Console.WriteLine("ToggleLike failed!");
                MessageBox.Show("Failed to update like status in database.", "Error");

                // Refresh data to ensure UI matches database state
                FetchAndRefreshData();
            }

            Console.WriteLine($"=== LIKE CLICK END ===");
        }

        private void wrapper_panel_Paint(object sender, PaintEventArgs e)
        {

        }

        // ... rest of your UC_SinglePost.cs code ...

        // UC_SinglePost.cs - Inside the UC_SinglePost class
        // ... (After public int CommentsCount { get; set; } = 0;)

        // --- New Fields and Properties for Like/Comment Functionality ---
        private bool _isLiked = false;
        public bool IsLiked
        {
            get { return _isLiked; }
            set
            {
                _isLiked = value;
                // The setter calls a helper to update the visual icon whenever the state changes
                UpdateLikeIcon();
            }
        }

        // --- Events to communicate with the Parent Form (Feed_Form) ---
        // Notifies the parent that the like state changed. The parent will handle the DB/Stack update.
        public event EventHandler PostLiked;

        // Notifies the parent that a comment was posted, passing the comment text.
        public event EventHandler<string> CommentPosted;



        // UC_SinglePost.cs - Inside the UC_SinglePost class
        // --- Helper Method for Like Icon Visual Update ---

        // --- Helper Method for Like Icon Visual Update (MODIFIED) ---
        private void UpdateLikeIcon()
        {
            if (_isLikedByCurrentUser)
            {
                // Use BackgroundImage to match designer
                like_icon.BackgroundImage = global::front_End.Properties.Resources.red_heart; // Make sure this resource exists!
            }
            else
            {
                like_icon.BackgroundImage = global::front_End.Properties.Resources.heart;
            }
        }
        // --- UpdateDisplay Method (MODIFIED) ---
        public void UpdateDisplay()
        {
            // Set static post content
            Username_lbl.Text = this.Username ?? "Unknown User"; // Your Username label
            timestamp.Text = this.Timestamp?.ToString("yyyy-MM-dd HH:mm") ?? ""; // Your timestamp label
            description.Text = this.Description ?? ""; // Your description label

            // Set dynamic post content (based on fetched data)
            like_lbl.Text = _likesCount.ToString(); // Your like_lbl
            cmnt_lbl.Text = _commentsCount.ToString(); // Your cmnt_lbl

            // Update the like icon based on the current fetched state
            UpdateLikeIcon();


        }

        public void ClearPostData()
        {
            PostId = null;
            Username = null;
            Description = null;
            Keyword = null;
            Timestamp = null;
            _likesCount = 0;
            _commentsCount = 0;
            _isLikedByCurrentUser = false;
            CurrentUserId = 0;
            _comments.Clear();

            // Clear comments panel
            foreach (Control control in guna2Panel6.Controls)
            {
                if (control != show_comments)
                    control.Dispose();
            }

            UpdateDisplay();
            ShowNoCommentsMessage();
        }



        private void cmnt_icon_Click(object sender, EventArgs e)
        {
            // Optionally focus on comment box when comment icon is clicked
            comment_box.Focus();
        }
        // Add Enter key support for comment box
        private void comment_box_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                PostComment(comment_box.Text.Trim());
            }
        }

    }
}
