using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using backend.BL;
using backend;
using backend.BL.Models;
namespace front_End.UI
{
    public partial class Friends : Form
    {
        public Friends()
        {
            InitializeComponent();
            
        }

        private void Friends_Load(object sender, EventArgs e)
        {
            SetupSearchDataGridView();
            LoadNonFriends(); 
        }

        private void SetupSearchDataGridView()
        {

            guna2DataGridView1.Columns.Clear();

            
            guna2DataGridView1.Columns.Add("Username", "User Name");
            guna2DataGridView1.Columns.Add("Bio", "Bio");
            guna2DataGridView1.Columns.Add("UserId", "User ID"); 

            
            DataGridViewButtonColumn addFriendColumn = new DataGridViewButtonColumn();
            addFriendColumn.Name = "AddFriend";
            addFriendColumn.HeaderText = "Action";
            addFriendColumn.Text = "Add Friend";
            addFriendColumn.UseColumnTextForButtonValue = true;
            guna2DataGridView1.Columns.Add(addFriendColumn);
            guna2DataGridView1.Columns["Username"].Width = 150;
            guna2DataGridView1.Columns["Bio"].Width = 200;
            guna2DataGridView1.Columns["UserId"].Width = 0; 
            guna2DataGridView1.Columns["AddFriend"].Width = 100;

            // Hide UserId column
            guna2DataGridView1.Columns["UserId"].Visible = false;

            
            guna2DataGridView1.EnableHeadersVisualStyles = false;
            guna2DataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(235, 77, 121);
            guna2DataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            guna2DataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            guna2DataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            
            guna2DataGridView1.ColumnHeadersHeight = 40;
            
            guna2DataGridView1.GridColor = Color.FromArgb(200, 200, 200);
            guna2DataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            guna2DataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            guna2DataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            guna2DataGridView1.DefaultCellStyle.ForeColor = Color.Black;

            // Style the Username column specifically
            guna2DataGridView1.Columns["Username"].DefaultCellStyle.ForeColor = Color.FromArgb(235, 77, 121);
            guna2DataGridView1.Columns["Username"].DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);

            // Style the Bio column
            guna2DataGridView1.Columns["Bio"].DefaultCellStyle.ForeColor = Color.DarkGray;

            guna2DataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 248, 248);
            
            guna2DataGridView1.RowHeadersVisible = false;
            guna2DataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            guna2DataGridView1.BackgroundColor = Color.White;
            guna2DataGridView1.BorderStyle = BorderStyle.FixedSingle;

            guna2DataGridView1.Columns["AddFriend"].DefaultCellStyle.BackColor = Color.FromArgb(235, 77, 121);
            guna2DataGridView1.Columns["AddFriend"].DefaultCellStyle.ForeColor = Color.White;
            guna2DataGridView1.Columns["AddFriend"].DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            guna2DataGridView1.Columns["AddFriend"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            view_lbl.Text = "Find Friends";
            count_post.Text = "Total Users: 0";
        }

        private void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            var grid = (DataGridView)sender;

            if (grid.Columns[e.ColumnIndex].Name == "AddFriend")
            {
                
                grid.Enabled = false;

                try
                {
                    

                    int targetUserId = Convert.ToInt32(grid.Rows[e.RowIndex].Cells["UserId"].Value);
                    string username = grid.Rows[e.RowIndex].Cells["Username"].Value?.ToString() ?? "Unknown User";

                    Console.WriteLine($"DEBUG: Sending friend request to UserID: {targetUserId}, Username: {username}");

                    SendFriendRequest(targetUserId, username);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error processing friend request: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    
                    grid.Enabled = true;
                }
            }
        }

        private void SendFriendRequest(int targetUserId, string username)
        {
            try
            {
                
                if (!backend.LoggedInUser.UserId.HasValue)
                {
                    MessageBox.Show("Please log in first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int currentUserId = backend.LoggedInUser.UserId.Value;

                Console.WriteLine($"=== SEND FRIEND REQUEST DEBUG ===");
                Console.WriteLine($"Current User ID: {currentUserId}");
                Console.WriteLine($"Target User ID: {targetUserId}");
                Console.WriteLine($"Target Username: {username}");

                
                bool success = FriendBL.SendFriendRequest(currentUserId, targetUserId);

                if (success)
                {
                    MessageBox.Show($"Friend request sent to {username} successfully!", "Request Sent",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    
                    RemoveUserFromGrid(targetUserId);
                }
                else
                {
                    MessageBox.Show("Failed to send friend request. Please try again.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR DETAILS:");
                Console.WriteLine($"Current User ID: {backend.LoggedInUser.UserId}");
                Console.WriteLine($"Target User ID: {targetUserId}");
                Console.WriteLine($"Error: {ex.Message}");

                
                if (ex.Message.Contains("already friends with this user") ||
                    ex.Message.Contains("Friend request already sent") ||
                    ex.Message.Contains("does not exist"))
                {
                    
                    MessageBox.Show($"{ex.Message}. Removing from list.", "Info",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RemoveUserFromGrid(targetUserId);
                }
                else if (ex.Message.Contains("foreign key constraint"))
                {
                    MessageBox.Show($"Invalid user selected. The user may have been deleted from the system.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    RemoveUserFromGrid(targetUserId); 
                }
                else
                {
                    MessageBox.Show($"Error sending friend request: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void RemoveUserFromGrid(int userId)
        {
            foreach (DataGridViewRow row in guna2DataGridView1.Rows)
            {
                if (row.Cells["UserId"].Value != null &&
                    Convert.ToInt32(row.Cells["UserId"].Value) == userId)
                {
                    guna2DataGridView1.Rows.Remove(row);
                    UpdateUserCount();
                    break;
                }
            }
        }

        private void LoadNonFriends()
        {
            try
            {
                if (!backend.LoggedInUser.UserId.HasValue)
                {
                    MessageBox.Show("Please log in first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int currentUserId = backend.LoggedInUser.UserId.Value;

                Console.WriteLine($"=== LOADING AVAILABLE USERS FOR FRIEND REQUESTS: {currentUserId} ===");

                
                List<User> availableUsers = FriendBL.GetAvailableUsersForFriendRequests(currentUserId);

                Console.WriteLine($"Found {availableUsers.Count} available users");

                guna2DataGridView1.Rows.Clear();

                
                foreach (var user in availableUsers)
                {
                    guna2DataGridView1.Rows.Add(
                        user.Username,
                        user.Bio ?? "No bio available",
                        user.UserId
                    );
                    Console.WriteLine($"Added to grid: {user.Username} (ID: {user.UserId}) - Bio: {user.Bio}");
                }

                UpdateUserCount();

                Console.WriteLine("=== CURRENT GRID USER IDs ===");
                foreach (DataGridViewRow row in guna2DataGridView1.Rows)
                {
                    if (row.Cells["UserId"].Value != null)
                    {
                        Console.WriteLine($"Grid Row - UserID: {row.Cells["UserId"].Value}, Username: {row.Cells["Username"].Value}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR in LoadNonFriends: {ex.Message}");
                MessageBox.Show($"Error loading users: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SearchNonFriends(string searchTerm)
        {
            try
            {
                if (!backend.LoggedInUser.UserId.HasValue)
                {
                    MessageBox.Show("Please log in first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int currentUserId = backend.LoggedInUser.UserId.Value;

                Console.WriteLine($"=== SEARCHING USERS ===");
                Console.WriteLine($"Current User ID: {currentUserId}");
                Console.WriteLine($"Search Term: {searchTerm}");

                List<User> searchResults = FriendBL.SearchAvailableUsersForFriendRequests(currentUserId, searchTerm);

                Console.WriteLine($"Found {searchResults.Count} search results");


                guna2DataGridView1.Rows.Clear();

                
                foreach (var user in searchResults)
                {
                    guna2DataGridView1.Rows.Add(
                        user.Username,
                        user.Bio ?? "No bio available",
                        user.UserId
                    );
                    Console.WriteLine($"Added search result: {user.Username} (ID: {user.UserId})");
                }

                UpdateUserCount();

                
                if (searchResults.Count == 0)
                {
                    MessageBox.Show($"No users found matching '{searchTerm}'", "Search Results",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR in SearchNonFriends: {ex.Message}");
                MessageBox.Show($"Error searching users: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        private void UpdateUserCount()
        {
            count_post.Text = $"Total Users: {guna2DataGridView1.Rows.Count - 1}";
        }

        
        private void guna2PictureBox6_Click(object sender, EventArgs e)
        {
            try
            {
                string searchTerm = guna2TextBox1.Text.Trim();
                Console.WriteLine($"=== SEARCH INITIATED ===");
                Console.WriteLine($"Search term: '{searchTerm}'");

                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    
                    Console.WriteLine("Empty search term - loading all available users");
                    LoadNonFriends();
                }
                else
                {

                    Console.WriteLine($"Searching for users with term: '{searchTerm}'");
                    SearchNonFriends(searchTerm);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR in search click: {ex.Message}");
                MessageBox.Show($"Error during search: {ex.Message}", "Search Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
        private void guna2TextBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                guna2PictureBox6_Click(sender, e);
                e.Handled = true; 
            }
        }

        
        private void RefreshData()
        {
            LoadNonFriends();
        }

        private void guna2Button6_Click(object sender, EventArgs e)
        {
            Requests request = new Requests();
            request.Show();
            this.Hide();
        }

        private void requests_Click(object sender, EventArgs e)
        {
            Friends friend = new Friends();
            friend.Show();
            this.Hide();
        }

        
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshData();
        }


        private void Friends_FormClosing(object sender, FormClosingEventArgs e)
        {
            
            guna2DataGridView1.CellContentClick -= guna2DataGridView1_CellContentClick;
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            main m = new main();
            m.Show();
            this.Hide();
        }

        private void view_lbl_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            Profile p = new Profile();
            p.Show();
            this.Hide();
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            Feed_From f = new Feed_From();
            f.Show();
            this.Hide();
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            Post p = new Post();
            p.Show();
            this.Hide();
        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Hide();
        }
    }
}