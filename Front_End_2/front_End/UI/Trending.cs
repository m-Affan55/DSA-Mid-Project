using backend.BL;
using backend.DS;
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
    public partial class Trending : Form
    {
        private Dequeue<backend.BL.Post> _trendingDequeue;
        private backend.BL.Post _currentDisplayedPost;
        private int _currentUserId;

        public Trending()
        {
            InitializeComponent();

            
            _currentUserId = backend.LoggedInUser.UserId ?? 1;

            _trendingDequeue = new Dequeue<backend.BL.Post>();
            this.Load += Trending_Load;
            uC_SinglePost1.PostLiked += UC_SinglePost1_PostLiked;
            uC_SinglePost1.CommentPosted += UC_SinglePost1_CommentPosted; 


            btnnext.Click += btnnext_Click;
            btnback.Click += btnback_Click;

            
            guna2PictureBox6.Click += btnSearch_Click;
        }

        
        private void UC_SinglePost1_CommentPosted(object sender, string commentText)
        {

            if (_currentDisplayedPost != null)
            {
                
                uC_SinglePost1.FetchAndRefreshData();

            }
        }


        private void Trending_Load(object sender, EventArgs e)
        {
            LoadTrendingPosts(); 
        }

        private void LoadTrendingPosts()
        {
            try
            {
                List<backend.BL.Post> trendingPosts = backend.BL.Post.GetTrendingPosts();

                // debugging kr rhy : what's being returned
                Console.WriteLine($"Trending posts count: {trendingPosts?.Count ?? 0}");
                if (trendingPosts != null && trendingPosts.Count > 0)
                {
                    foreach (var post in trendingPosts)
                    {
                        Console.WriteLine($"Post ID: {post.PostId}, Likes: {backend.BL.Post.GetPostLikesCount(post.PostId)}");
                    }
                }

                LoadPostsIntoDequeue(trendingPosts);

                if (trendingPosts == null || trendingPosts.Count == 0)
                {
                    MessageBox.Show("No posts available to show trending.", "Empty Feed",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading trending posts: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPostsIntoDequeue(List<backend.BL.Post> postsToLoad)
        {
            _trendingDequeue.Clear();
            _currentDisplayedPost = null;

            Console.WriteLine($"LoadPostsIntoDequeue: Loading {postsToLoad?.Count ?? 0} posts");

            try
            {
                if (postsToLoad != null && postsToLoad.Count > 0)
                {
                    foreach (var post in postsToLoad)
                    {
                        _trendingDequeue.AddBack(post);
                        Console.WriteLine($"Added to dequeue - Post ID: {post.PostId}");
                    }

                    Console.WriteLine($"Dequeue count after loading: {_trendingDequeue.Count}");

                    // Display the first post by removing it from dequeue
                    _currentDisplayedPost = _trendingDequeue.RemoveFront();
                    Console.WriteLine($"Displaying post: {_currentDisplayedPost?.PostId}");
                    DisplayPostOnUI(_currentDisplayedPost);
                }
                else
                {
                    Console.WriteLine("No posts to load, displaying null");
                    DisplayPostOnUI(null);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in LoadPostsIntoDequeue: {ex.Message}");
                MessageBox.Show($"Error loading posts: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                UpdateNavigationButtonStates();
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
            uC_SinglePost1.Username = backend.BL.UserBL.GetUsernameById(post.UserId);
            uC_SinglePost1.Description = post.Description;
            uC_SinglePost1.Keyword = post.Keyword;
            uC_SinglePost1.Timestamp = post.CreatedAt;
            uC_SinglePost1.CurrentUserId = _currentUserId;

            Console.WriteLine($"Displaying Trending Post {post.PostId} for User {_currentUserId}");

            uC_SinglePost1.FetchAndRefreshData();
            uC_SinglePost1.HideNoCommentsMessage();
        }

        private void UpdateNavigationButtonStates()
        {
            if (_trendingDequeue.Count > 0 || _currentDisplayedPost != null)
            {
                btnnext.Enabled = true;
                btnback.Enabled = true;
            }
            else
            {
                btnnext.Enabled = false;
                btnback.Enabled = false;
            }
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

                if (_currentDisplayedPost != null)
                {
                    DisplayPostOnUI(_currentDisplayedPost);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating like status: {ex.Message}", "Like Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnnext_Click(object sender, EventArgs e)
        {
            if (!_trendingDequeue.IsEmpty())
            {
                // Remove current post from front and add to back (circular navigation)
                if (_currentDisplayedPost != null)
                {
                    _trendingDequeue.AddBack(_currentDisplayedPost);
                }

                _currentDisplayedPost = _trendingDequeue.RemoveFront();
                DisplayPostOnUI(_currentDisplayedPost);
            }
            else
            {
                MessageBox.Show("No more trending posts.", "End of Feed",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                _currentDisplayedPost = null;
                DisplayPostOnUI(null);
            }
            UpdateNavigationButtonStates();
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            if (!_trendingDequeue.IsEmpty())
            {
                // Remove current post and add to front
                if (_currentDisplayedPost != null)
                {
                    _trendingDequeue.AddFront(_currentDisplayedPost);
                }

                _currentDisplayedPost = _trendingDequeue.RemoveBack();
                DisplayPostOnUI(_currentDisplayedPost);
            }
            else
            {
                MessageBox.Show("No posts to navigate back to.", "Start of Feed",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                _currentDisplayedPost = null;
                DisplayPostOnUI(null);
            }
            UpdateNavigationButtonStates();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = guna2TextBox1.Text.Trim();

            if (string.IsNullOrEmpty(keyword))
            {
                MessageBox.Show("Please enter a keyword to search trending posts.", "Search Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LoadTrendingPosts(); 
                return;
            }

            try
            {
                Console.WriteLine($"=== SEARCH INITIATED ===");
                Console.WriteLine($"Search keyword: '{keyword}'");

                
                List<backend.BL.Post> searchResults = backend.BL.Post.GetPostsByKeyword(keyword);

                Console.WriteLine($"Raw search results count: {searchResults?.Count ?? 0}");

                if (searchResults != null && searchResults.Count > 0)
                {
                    foreach (var post in searchResults)
                    {
                        Console.WriteLine($"Found Post ID: {post.PostId}, Keyword: '{post.Keyword}'");
                    }
                }
                else
                {
                    Console.WriteLine("No posts found for the given keyword.");
                    MessageBox.Show("No trending posts found for the given keyword.", "Press Trending button To view Trend Posts!",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                
                var searchResultsWithLikes = new List<backend.BL.PostWithLikes>();
                foreach (var post in searchResults)
                {
                    int likeCount = backend.BL.Post.GetPostLikesCount(post.PostId);
                    searchResultsWithLikes.Add(new backend.BL.PostWithLikes(post, likeCount));
                    Console.WriteLine($"Post {post.PostId}: Likes = {likeCount}, Created: {post.CreatedAt}");
                }

                
                Console.WriteLine("Applying trending sort...");
                backend.BL.Post.BubbleSortTrendingPosts(searchResultsWithLikes);

                
                List<backend.BL.Post> sortedSearchResults = new List<backend.BL.Post>();
                foreach (var postWithLikes in searchResultsWithLikes)
                {
                    sortedSearchResults.Add(postWithLikes.Post);
                    Console.WriteLine($"Sorted - Post {postWithLikes.Post.PostId}: Likes = {postWithLikes.LikeCount}");
                }

                Console.WriteLine($"Final sorted results count: {sortedSearchResults.Count}");

                
                LoadPostsIntoDequeue(sortedSearchResults);

                if (sortedSearchResults.Count == 0)
                {
                    MessageBox.Show("No trending posts found for the given keyword.", "Search Results",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"Found {sortedSearchResults.Count} posts for keyword '{keyword}'", "Search Successful",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Search error: {ex.Message}");
                MessageBox.Show($"Error searching posts: {ex.Message}", "Search Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
        private void guna2Button1_Click(object sender, EventArgs e)
        {
            Profile profile = new Profile();
            profile.Show();
            this.Hide();
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            Friends friends = new Friends();
            friends.Show();
            this.Hide();
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            Feed_From feed = new Feed_From();
            feed.Show();
            this.Hide();
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            Post post = new Post();
            post.Show();
            this.Hide();
        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            Form1 login = new Form1();
            login.Show();
            this.Hide();
        }

        private void btnnext_Click_1(object sender, EventArgs e)
        {

        }

        private void guna2PictureBox6_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button6_Click(object sender, EventArgs e)
        {
            Trending t = new Trending();
            t.Show();
            this.Hide();
        }

        private void guna2Button1_Click_1(object sender, EventArgs e)
        {
            Profile p = new Profile();
            p.Show();
            this.Hide();
        }

        private void guna2Button2_Click_1(object sender, EventArgs e)
        {
            main m = new main();
            m.Show();
            this.Hide();
        }

        private void guna2Button3_Click_1(object sender, EventArgs e)
        {
            Feed_From f = new Feed_From();
            f.Show();
            this.Hide();
        }

        private void guna2Button4_Click_1(object sender, EventArgs e)
        {
            Post p = new Post();    
            p.Show(); this.Hide();
        }

        private void guna2Button5_Click_1(object sender, EventArgs e)
        {
            Form1 f = new Form1();  
            f.Show();
            this.Hide();
        }
    }
}