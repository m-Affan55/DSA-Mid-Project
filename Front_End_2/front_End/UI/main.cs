using backend;
using backend.BL;
using backend.BL.Models;
using backend.BL.Models.backend.Models;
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
    public partial class main : Form
    {
        private backend.DS.LinkedList<Friend> _friendsLinkedList = new backend.DS.LinkedList<Friend>();

        public main()
        {
            InitializeComponent();
            SetupFriendsDataGridView();
            LoadFriends();
            SetupEventHandlers();

        }

        
        private void main_Load(object sender, EventArgs e)
        {
        
        }

        private void SetupEventHandlers()
        {
            
            guna2PictureBox6.Click += guna2PictureBox6_Click;

            
            guna2TextBox1.KeyPress += guna2TextBox1_KeyPress;

            
            guna2Button7.Click += guna2Button7_Click;
        }

        private void SetupFriendsDataGridView()
        {
            
            guna2DataGridView1.Columns.Clear();

            // Add columns
            guna2DataGridView1.Columns.Add("Friend_username", "Username");
            guna2DataGridView1.Columns.Add("Bio", "Bio");
            guna2DataGridView1.Columns.Add("Added_At", "Added At");

            // Set column widths
            guna2DataGridView1.Columns["Friend_username"].Width = 150;
            guna2DataGridView1.Columns["Bio"].Width = 250;
            guna2DataGridView1.Columns["Added_At"].Width = 120;

            
            guna2DataGridView1.EnableHeadersVisualStyles = false;
            guna2DataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(235, 77, 121); // Pink color
            guna2DataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            guna2DataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            guna2DataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Set header height
            guna2DataGridView1.ColumnHeadersHeight = 40;


            
            guna2DataGridView1.GridColor = Color.FromArgb(200, 200, 200); // Light gray grid lines
            guna2DataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            guna2DataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            
            guna2DataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            guna2DataGridView1.DefaultCellStyle.ForeColor = Color.Black;

            // Style the Username column specifically
            guna2DataGridView1.Columns["Friend_username"].DefaultCellStyle.ForeColor = Color.FromArgb(235, 77, 121); // Pink color
            guna2DataGridView1.Columns["Friend_username"].DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);

            // Style the Bio column
            guna2DataGridView1.Columns["Bio"].DefaultCellStyle.ForeColor = Color.DarkGray;

            // Style the Added At column
            guna2DataGridView1.Columns["Added_At"].DefaultCellStyle.ForeColor = Color.FromArgb(100, 100, 100);
            guna2DataGridView1.Columns["Added_At"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            // Alternate row colors for better readability
            guna2DataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 248, 248);
            // ======================

            // General DataGridView settings
            guna2DataGridView1.RowHeadersVisible = false;
            guna2DataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            guna2DataGridView1.BackgroundColor = Color.White;
            guna2DataGridView1.BorderStyle = BorderStyle.None;

            // Update form labels
            view_lbl.Text = "View Your Friends";
            count_post.Text = "Total Friends: 0";
        }

        private void LoadFriends()
        {
            try
            {
                Console.WriteLine("1. Starting LoadFriends");

                if (!backend.LoggedInUser.UserId.HasValue)
                {
                    MessageBox.Show("Please log in first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                Console.WriteLine("2. User ID check passed");

                int currentUserId = backend.LoggedInUser.UserId.Value;
                Console.WriteLine($"3. Current User ID: {currentUserId}");

                List<Friend> friends = FriendBL.GetFriends(currentUserId);
                Console.WriteLine($"4. Got friends list: {friends.Count} friends");

                _friendsLinkedList.Clear();
                Console.WriteLine("5. Cleared linked list");

                foreach (var friend in friends)
                {
                    _friendsLinkedList.AddLast(friend);
                }
                Console.WriteLine("6. Added friends to linked list");

                guna2DataGridView1.Rows.Clear();
                Console.WriteLine("7. Cleared grid rows");

                DisplayFriendsFromLinkedList();
                Console.WriteLine("8. Displayed friends from linked list");

                UpdateFriendCount();
                Console.WriteLine("9. Updated friend count");

                if (friends.Count == 0)
                {
                    MessageBox.Show("No friends found. Start by sending friend requests to other users!", "No Friends",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Console.WriteLine("10. Showed 'no friends' message");
                }

                Console.WriteLine("11. LoadFriends completed successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR in LoadFriends: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                MessageBox.Show($"CRITICAL ERROR: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayFriendsFromLinkedList()
        {
            guna2DataGridView1.Rows.Clear();

            if (_friendsLinkedList.Count == 0)
            {
                Console.WriteLine("No friends in linked list");
                return;
            }

            var currentNode = _friendsLinkedList.head;
            int rowCount = 0;

            while (currentNode != null)
            {
                Friend friend = currentNode.Data;

                guna2DataGridView1.Rows.Add(
                    friend.Username,
                    friend.Bio ?? "No bio available",
                    friend.CreatedAt.ToString("yyyy-MM-dd HH:mm")
                );

                Console.WriteLine($"Added to grid from linked list: {friend.Username} (ID: {friend.User2Id})");

                currentNode = currentNode.Next;
                rowCount++;
            }

            Console.WriteLine($"Displayed {rowCount} friends from linked list");
        }

        private void SearchFriends(string searchTerm)
        {
            try
            {
                if (!backend.LoggedInUser.UserId.HasValue)
                {
                    MessageBox.Show("Please log in first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    
                    DisplayFriendsFromLinkedList();
                    UpdateFriendCount();
                    return;
                }

                Console.WriteLine($"=== SEARCHING FRIENDS FOR: '{searchTerm}' ===");


                guna2DataGridView1.Rows.Clear();

                
                var searchResults = SearchFriendsInLinkedList(searchTerm);

                
                foreach (var friend in searchResults)
                {
                    guna2DataGridView1.Rows.Add(
                        friend.Username,
                        friend.Bio ?? "No bio available",
                        friend.CreatedAt.ToString("yyyy-MM-dd HH:mm")
                    );
                }

                UpdateFriendCount();

                
                if (searchResults.Count == 0)
                {
                    MessageBox.Show($"No friends found with username containing '{searchTerm}'.", "Search Results",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                Console.WriteLine($"Found {searchResults.Count} friends matching '{searchTerm}'");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR in SearchFriends: {ex.Message}");
                MessageBox.Show($"Error searching friends: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private List<Friend> SearchFriendsInLinkedList(string searchTerm)
        {
            var results = new List<Friend>();

            if (_friendsLinkedList.Count == 0)
                return results;

            var currentNode = _friendsLinkedList.head;

            while (currentNode != null)
            {
                Friend friend = currentNode.Data;

                
                if (friend.Username.IndexOf(searchTerm, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    results.Add(friend);
                }

                currentNode = currentNode.Next;
            }

            return results;
        }


        private void Sort_list(Friend[] friendsArray)
        {
            int n = friendsArray.Length;
            bool swapped;

            for (int i = 0; i < n - 1; i++)
            {
                swapped = false;
                for (int j = 0; j < n - i - 1; j++)
                {
                    // For oldest first: if current is new than next, swap them
                    if (friendsArray[j].CreatedAt > friendsArray[j + 1].CreatedAt)
                    {
                        // Swap the elements
                        Friend temp = friendsArray[j];
                        friendsArray[j] = friendsArray[j + 1];
                        friendsArray[j + 1] = temp;
                        swapped = true;
                    }
                }

                // If no swapping occurred, array is already sorted
                if (!swapped)
                    break;
            }
        }

        private void SortFriendsByDateAdded()
        {
            try
            {
                if (_friendsLinkedList.Count == 0)
                {
                    MessageBox.Show("No friends to sort.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                Console.WriteLine("=== SORTING FRIENDS BY DATE ADDED (OLDEST FIRST) ===");

                // Copy linked list elements to array
                Friend[] friendsArray = new Friend[_friendsLinkedList.Count];

                var currentNode = _friendsLinkedList.head;
                int index = 0;

                while (currentNode != null)
                {
                    friendsArray[index] = currentNode.Data;
                    currentNode = currentNode.Next;
                    index++;
                }

                Sort_list(friendsArray);
                // Clear the linked list
                _friendsLinkedList.Clear();

                
                foreach (var friend in friendsArray)
                {
                    _friendsLinkedList.AddLast(friend);
                }

                
                DisplayFriendsFromLinkedList();
                UpdateFriendCount();

                MessageBox.Show("Friends sorted by date added (oldest first).", "Sort Complete",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                Console.WriteLine("Friends sorted successfully by date added (oldest first)");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR in SortFriendsByDateAdded: {ex.Message}");
                MessageBox.Show($"Error sorting friends: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateFriendCount()
        {
            int actualRowCount = 0;
            foreach (DataGridViewRow row in guna2DataGridView1.Rows)
            {
                if (!row.IsNewRow)
                {
                    actualRowCount++;
                }
            }
            count_post.Text = $"Total Friends: {actualRowCount}";
            Console.WriteLine($"Updated friend count to {actualRowCount}");
        }

        private void DisplayLinkedListStatus()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("=== LINKED LIST STATUS (MAIN FORM) ===");
            sb.AppendLine("Current Friends in Linked List:");

            if (_friendsLinkedList.Count == 0)
            {
                sb.AppendLine("Empty - No friends yet");
            }
            else
            {
                var currentNode = _friendsLinkedList.head;
                int index = 1;

                while (currentNode != null)
                {
                    Friend friend = currentNode.Data;
                    sb.AppendLine($"{index}. {friend.Username} (Friend ID: {friend.User2Id}) - Added: {friend.CreatedAt}");
                    currentNode = currentNode.Next;
                    index++;
                }
            }

            sb.AppendLine($"Total friends in linked list: {_friendsLinkedList.Count}");
            Console.WriteLine(sb.ToString());
        }

        
        private void guna2PictureBox6_Click(object sender, EventArgs e)
        {
            string searchTerm = guna2TextBox1.Text.Trim();
            SearchFriends(searchTerm);
        }

        
        private void guna2TextBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                guna2PictureBox6_Click(sender, e);
                e.Handled = true; // Prevent the beep sound
            }
        }

        
        private void RefreshFriends()
        {
            LoadFriends();
        }


        private void requests_Click(object sender, EventArgs e)
        {
            front_End.UI.Friends fr = new front_End.UI.Friends();
            fr.Show();
            this.Hide();
        }

        private void guna2Button6_Click(object sender, EventArgs e)
        {
            Requests r = new Requests();
            r.Show();
            this.Hide();
        }

        
        private void main_FormClosing(object sender, FormClosingEventArgs e)
        {
            
        }

        
        
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshFriends();
        }

       
        private void guna2Button7_Click(object sender, EventArgs e)
        {
            SortFriendsByDateAdded();
        }

        private void guna2PictureBox6_Click_1(object sender, EventArgs e)
        {
            string text = guna2TextBox1.Text.Trim();
            if(text != null)
            {
                SearchFriends(text);
            }
            else
            {
                MessageBox.Show("Please Enter user name First ");
            }
            
        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            Form1 f = new Form1();
            f.Show();   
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
            Feed_From f = new Feed_From();
            f.Show(); this.Hide();  
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            main m = new main();
            m.Show(); this.Hide();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            Profile p = new Profile();
            p.Show();
            this.Hide();
        }
    }
}