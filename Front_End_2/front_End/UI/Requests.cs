using backend;
using backend.BL;
using backend.BL.Models;
using backend.BL.Models.backend.Models;
using backend.DL;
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
    public partial class Requests : Form
    {
        private backend.DS.LinkedList<Friend> _acceptedFriendsLinkedList = new backend.DS.LinkedList<Friend>();

        public Requests()
        {
            InitializeComponent();

            Console.WriteLine("=== REQUESTS FORM CONSTRUCTOR ===");

            SetupRequestsDataGridView();

            this.guna2TextBox1.KeyPress += new KeyPressEventHandler(guna2TextBox1_KeyPress);

            // LOAD DATA IMMEDIATELY
            LoadPendingRequests();

            Console.WriteLine("=== CONSTRUCTOR COMPLETE ===");
        }

        private void SetupRequestsDataGridView()
        {
            
            bool acceptColumnExists = guna2DataGridView1.Columns.Contains("Accept");
            bool rejectColumnExists = guna2DataGridView1.Columns.Contains("Reject");

            if (!acceptColumnExists)
            {
                DataGridViewButtonColumn acceptColumn = new DataGridViewButtonColumn();
                acceptColumn.Name = "Accept";
                acceptColumn.HeaderText = "Accept";
                acceptColumn.Text = "Accept";
                acceptColumn.UseColumnTextForButtonValue = true;
                guna2DataGridView1.Columns.Add(acceptColumn);
            }

            if (!rejectColumnExists)
            {
                DataGridViewButtonColumn rejectColumn = new DataGridViewButtonColumn();
                rejectColumn.Name = "Reject";
                rejectColumn.HeaderText = "Reject";
                rejectColumn.Text = "Reject";
                rejectColumn.UseColumnTextForButtonValue = true;
                guna2DataGridView1.Columns.Add(rejectColumn);
            }

            if (guna2DataGridView1.Columns.Contains("Friend_username"))
                guna2DataGridView1.Columns["Friend_username"].Width = 150;
            if (guna2DataGridView1.Columns.Contains("Bio"))
                guna2DataGridView1.Columns["Bio"].Width = 200;
            if (guna2DataGridView1.Columns.Contains("Accept"))
                guna2DataGridView1.Columns["Accept"].Width = 80;
            if (guna2DataGridView1.Columns.Contains("Reject"))
                guna2DataGridView1.Columns["Reject"].Width = 80;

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

            if (guna2DataGridView1.Columns.Contains("Friend_username"))
            {
                guna2DataGridView1.Columns["Friend_username"].DefaultCellStyle.ForeColor = Color.FromArgb(235, 77, 121);
                guna2DataGridView1.Columns["Friend_username"].DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            }

            if (guna2DataGridView1.Columns.Contains("Bio"))
            {
                guna2DataGridView1.Columns["Bio"].DefaultCellStyle.ForeColor = Color.DarkGray;
            }

            guna2DataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 248, 248);
            
            guna2DataGridView1.RowHeadersVisible = false;
            guna2DataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            guna2DataGridView1.BackgroundColor = Color.White;
            guna2DataGridView1.BorderStyle = BorderStyle.None;

            if (guna2DataGridView1.Columns.Contains("Accept"))
            {
                guna2DataGridView1.Columns["Accept"].DefaultCellStyle.BackColor = Color.FromArgb(76, 175, 80);
                guna2DataGridView1.Columns["Accept"].DefaultCellStyle.ForeColor = Color.White;
                guna2DataGridView1.Columns["Accept"].DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                guna2DataGridView1.Columns["Accept"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (guna2DataGridView1.Columns.Contains("Reject"))
            {
                guna2DataGridView1.Columns["Reject"].DefaultCellStyle.BackColor = Color.FromArgb(244, 67, 54);
                guna2DataGridView1.Columns["Reject"].DefaultCellStyle.ForeColor = Color.White;
                guna2DataGridView1.Columns["Reject"].DefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                guna2DataGridView1.Columns["Reject"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            
            view_lbl.Text = "View Your Friend Requests";
            count_post.Text = "Total Requests: 0";

            Console.WriteLine("DEBUG: Grid setup completed successfully");
            Console.WriteLine($"DEBUG: Grid has {guna2DataGridView1.Columns.Count} columns");
            foreach (DataGridViewColumn col in guna2DataGridView1.Columns)
            {
                Console.WriteLine($"  - Column: {col.Name}, Type: {col.GetType().Name}");
            }
        }

        private void LoadPendingRequests()
        {
            try
            {
                if (!backend.LoggedInUser.UserId.HasValue)
                {
                    MessageBox.Show("Please log in first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int currentUserId = backend.LoggedInUser.UserId.Value;

                Console.WriteLine($"=== DEBUG: LOADING PENDING REQUESTS ===");
                Console.WriteLine($"Current User ID: {currentUserId}");

                DataTable pendingRequests = FriendRequestDL.GetPendingRequests(currentUserId);

                Console.WriteLine($"Rows returned from GetPendingRequests: {pendingRequests.Rows.Count}");

                guna2DataGridView1.Rows.Clear();

                foreach (DataRow row in pendingRequests.Rows)
                {
                    string username = row["from_username"]?.ToString() ?? "Unknown User";
                    string bio = row["bio"]?.ToString() ?? "No bio available";

                    int rowIndex = guna2DataGridView1.Rows.Add(username, bio);

                    var requestInfo = new
                    {
                        RequestId = Convert.ToInt32(row["request_id"]),
                        FromUserId = Convert.ToInt32(row["from_user_id"])
                    };
                    guna2DataGridView1.Rows[rowIndex].Tag = requestInfo;

                    Console.WriteLine($"DEBUG: Added {username} to grid with Request ID: {requestInfo.RequestId}");
                }

                UpdateRequestCount();

                Console.WriteLine($"DEBUG: Grid now has {guna2DataGridView1.Rows.Count} rows");

                if (guna2DataGridView1.Rows.Count == 0)
                {
                    MessageBox.Show($"No pending friend requests found for user {currentUserId}.",
                                  "No Requests Found",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    Console.WriteLine($"DEBUG: Successfully added {guna2DataGridView1.Rows.Count} requests to grid");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR in LoadPendingRequests: {ex.Message}");
                MessageBox.Show($"Error loading friend requests: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void guna2DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            Console.WriteLine($"=== CELL CLICK FIRED ===");
            Console.WriteLine($"Row: {e.RowIndex}, Column: {e.ColumnIndex}");

            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                Console.WriteLine("Invalid click - header or negative index");
                return;
            }

            try
            {
                var column = guna2DataGridView1.Columns[e.ColumnIndex];
                Console.WriteLine($"Column Name: {column.Name}");
                Console.WriteLine($"Column Type: {column.GetType().Name}");

                if (column is DataGridViewButtonColumn)
                {
                    Console.WriteLine($"Button column clicked: {column.Name}");

                    var requestInfo = guna2DataGridView1.Rows[e.RowIndex].Tag;
                    if (requestInfo == null)
                    {
                        Console.WriteLine("ERROR: No request info in Tag");
                        MessageBox.Show("Error: No request data found.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    string username = guna2DataGridView1.Rows[e.RowIndex].Cells["Friend_username"]?.Value?.ToString() ?? "Unknown";
                    string bio = guna2DataGridView1.Rows[e.RowIndex].Cells["Bio"]?.Value?.ToString() ?? "No bio";

                    int requestId = ((dynamic)requestInfo).RequestId;
                    int fromUserId = ((dynamic)requestInfo).FromUserId;

                    Console.WriteLine($"Processing: RequestId={requestId}, FromUserId={fromUserId}, Username={username}");

                    if (column.Name == "Accept")
                    {
                        Console.WriteLine("=== ACCEPT BUTTON CLICKED ===");
                        AcceptRequest(requestId, fromUserId, username, bio);
                    }
                    else if (column.Name == "Reject")
                    {
                        Console.WriteLine("=== REJECT BUTTON CLICKED ===");
                        RejectRequest(requestId, username);
                    }
                }
                else
                {
                    Console.WriteLine("Not a button column - click ignored");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR in CellClick: {ex.Message}");
                Console.WriteLine($"Stack: {ex.StackTrace}");
                MessageBox.Show($"Error processing click: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            Console.WriteLine($"=== CELL CLICK COMPLETE ===");
        }

        private void AcceptRequest(int requestId, int fromUserId, string username, string bio)
        {
            try
            {
                if (!backend.LoggedInUser.UserId.HasValue)
                {
                    MessageBox.Show("Please log in first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int currentUserId = backend.LoggedInUser.UserId.Value;

                Console.WriteLine($"DEBUG: Accepting request {requestId} from user {fromUserId}");

                Friend newFriend = new Friend
                {
                    User1Id = currentUserId,
                    User2Id = fromUserId,
                    Username = username,
                    Bio = bio,
                    CreatedAt = DateTime.Now
                };

                _acceptedFriendsLinkedList.AddLast(newFriend);

                
                bool success = FriendRequestBL.AcceptFriendRequest(requestId, fromUserId, currentUserId);

                if (success)
                {
                    MessageBox.Show($"Friend request from {username} accepted!", "Request Accepted",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    
                    RemoveRequestFromGrid(requestId);

                    DisplayLinkedListStatus("After Successful Acceptance");
                    DemonstrateLinkedListOperations();
                }
                else
                {

                    _acceptedFriendsLinkedList.Remove(newFriend);
                    MessageBox.Show("Failed to accept friend request. Please try again.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR in AcceptRequest: {ex.Message}");
                MessageBox.Show($"Error accepting friend request: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RejectRequest(int requestId, string username)
        {
            try
            {
                Console.WriteLine($"DEBUG: Rejecting request {requestId} from user {username}");

                DialogResult result = MessageBox.Show($"Are you sure you want to reject {username}'s friend request?",
                    "Confirm Rejection", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    bool success = FriendRequestBL.RejectFriendRequest(requestId);

                    if (success)
                    {
                        MessageBox.Show($"Friend request from {username} rejected.", "Request Rejected",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        RemoveRequestFromGrid(requestId);
                    }
                    else
                    {
                        MessageBox.Show("Failed to reject friend request. Please try again.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR in RejectRequest: {ex.Message}");
                MessageBox.Show($"Error rejecting friend request: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RemoveRequestFromGrid(int requestId)
        {
            Console.WriteLine($"DEBUG: Removing request {requestId} from grid");

            foreach (DataGridViewRow row in guna2DataGridView1.Rows)
            {
                if (row.Tag != null)
                {
                    int currentRequestId = ((dynamic)row.Tag).RequestId;
                    if (currentRequestId == requestId)
                    {
                        guna2DataGridView1.Rows.Remove(row);
                        UpdateRequestCount();
                        Console.WriteLine($"DEBUG: Successfully removed request {requestId} from grid");
                        break;
                    }
                }
            }
        }

        private void UpdateRequestCount()
        {
            int actualRowCount = 0;
            foreach (DataGridViewRow row in guna2DataGridView1.Rows)
            {
                if (!row.IsNewRow && row.Tag != null)
                {
                    actualRowCount++;
                }
            }
            count_post.Text = $"Total Requests: {actualRowCount}";
            Console.WriteLine($"DEBUG: Updated request count to {actualRowCount}");
        }

        private void DisplayLinkedListStatus(string stage)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"=== LINKED LIST STATUS ({stage}) ===");
            sb.AppendLine("Storing Complete Friend Objects:");

            if (_acceptedFriendsLinkedList.Count == 0)
            {
                sb.AppendLine("Empty - No friends accepted yet");
            }
            else
            {
                var currentNode = _acceptedFriendsLinkedList.head;
                int index = 1;

                while (currentNode != null)
                {
                    Friend friend = currentNode.Data;
                    sb.AppendLine($"{index}. {friend.Username} (ID: {friend.User2Id}) - Bio: {friend.Bio}");
                    currentNode = currentNode.Next;
                    index++;
                }
            }

            sb.AppendLine($"Total friends in linked list: {_acceptedFriendsLinkedList.Count}");
            Console.WriteLine(sb.ToString());
        }


        private void SearchRequests(string searchTerm)
        {
            try
            {
                if (!backend.LoggedInUser.UserId.HasValue)
                {
                    MessageBox.Show("Please log in first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int currentUserId = backend.LoggedInUser.UserId.Value;

                Console.WriteLine($"=== DEBUG: SEARCHING REQUESTS ===");
                Console.WriteLine($"Search Term: {searchTerm}");
                Console.WriteLine($"Current User ID: {currentUserId}");

                DataTable pendingRequests = FriendRequestDL.GetPendingRequests(currentUserId);

                Console.WriteLine($"Total rows from database: {pendingRequests.Rows.Count}");

                guna2DataGridView1.Rows.Clear();

                int foundCount = 0;

                foreach (DataRow row in pendingRequests.Rows)
                {
                    string username = row["from_username"]?.ToString() ?? "Unknown User";
                    string bio = row["bio"]?.ToString() ?? "No bio available";

                    bool matchesSearch = string.IsNullOrEmpty(searchTerm) ||
                                       username.IndexOf(searchTerm, StringComparison.OrdinalIgnoreCase) >= 0 ||
                                       bio.IndexOf(searchTerm, StringComparison.OrdinalIgnoreCase) >= 0;

                    if (matchesSearch)
                    {
                        int rowIndex = guna2DataGridView1.Rows.Add(username, bio);

                        var requestInfo = new
                        {
                            RequestId = Convert.ToInt32(row["request_id"]),
                            FromUserId = Convert.ToInt32(row["from_user_id"])
                        };
                        guna2DataGridView1.Rows[rowIndex].Tag = requestInfo;

                        Console.WriteLine($"DEBUG: Added {username} to grid with Request ID: {requestInfo.RequestId}");
                        foundCount++;
                    }
                }

                UpdateRequestCount();

                Console.WriteLine($"DEBUG: Search completed. Found {foundCount} matching requests");

                if (foundCount == 0 && !string.IsNullOrEmpty(searchTerm))
                {
                    MessageBox.Show($"No friend requests found matching '{searchTerm}'.",
                                  "No Results Found",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadPendingRequests();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR in SearchRequests: {ex.Message}");
                MessageBox.Show($"Error searching friend requests: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void guna2PictureBox6_Click(object sender, EventArgs e)
        {
            string searchTerm = guna2TextBox1.Text.Trim();

            if (string.IsNullOrEmpty(searchTerm))
            {
                LoadPendingRequests();
            }
            else
            {
                SearchRequests(searchTerm);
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


        private void DemonstrateLinkedListOperations()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("=== LINKED LIST OPERATIONS DEMONSTRATION ===");

            if (_acceptedFriendsLinkedList.Count > 0)
            {
                
                sb.AppendLine("--- Sorting Friends (Alphabetical) ---");
                var sortedFriends = SortFriendsAlphabetically();
                foreach (var friend in sortedFriends)
                {
                    sb.AppendLine($"- {friend.Username}");
                }

                
                sb.AppendLine("--- Searching Friends ---");
                string searchTerm = _acceptedFriendsLinkedList.head.Data.Username;
                var searchResults = SearchFriends(searchTerm);
                sb.AppendLine($"Search for '{searchTerm}': Found {searchResults.Count} results");
            }

            Console.WriteLine(sb.ToString());
        }

        private List<Friend> SortFriendsAlphabetically()
        {
            var friendsList = new List<Friend>();

            var currentNode = _acceptedFriendsLinkedList.head;
            while (currentNode != null)
            {
                friendsList.Add(currentNode.Data);
                currentNode = currentNode.Next;
            }

            return friendsList.OrderBy(f => f.Username).ToList();
        }

        private List<Friend> SearchFriends(string searchTerm)
        {
            var results = new List<Friend>();

            var currentNode = _acceptedFriendsLinkedList.head;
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

        private void Requests_Load(object sender, EventArgs e)
        {
            Console.WriteLine("=== REQUESTS FORM LOAD EVENT ===");
            Console.WriteLine("=== FORM LOAD EVENT COMPLETE ===");
        }

        //private void guna2PictureBox6_Click(object sender, EventArgs e)
        //{
        //    LoadPendingRequests();
        //}

        private void Requests_FormClosing(object sender, FormClosingEventArgs e)
        {
            
        }

        public backend.DS.LinkedList<Friend> GetAcceptedFriendsLinkedList()
        {
            return _acceptedFriendsLinkedList;
        }

        public List<Friend> GetSortedFriends()
        {
            return SortFriendsAlphabetically();
        }

        private void guna2Panel2_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void guna2Button7_Click(object sender, EventArgs e)
        {
            Profile p = new Profile();
            p.Show();
            this.Hide();
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            main m = new main();
            m.Show();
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

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            Friends f = new Friends();
            f.Show();
            this.Hide();
        }

        private void guna2Button6_Click(object sender, EventArgs e)
        {
            Requests r = new Requests();
            r.Show();
            this.Hide();
        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }
    }
}