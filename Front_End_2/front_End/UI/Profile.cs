using backend;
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
    public partial class Profile : Form
    {
        public Profile()
        {
            InitializeComponent();
            LoadCurrentUserProfile();            
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            Profile p = new Profile();
            p.Show();
            this.Hide();
        }

        
        private void LoadCurrentUserProfile()
        {
            try
            {
                if (LoggedInUser.UserId == null || LoggedInUser.UserId <= 0)
                {
                    MessageBox.Show("No user is logged in. Please log in first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                    return;
                }

                DataTable userData = UserBL.GetCurrentUserProfile(LoggedInUser.UserId.Value);

                if (userData != null && userData.Rows.Count > 0)
                {
                    DataRow userRow = userData.Rows[0];


                    txtCurrentUsername.Text = userRow["username"].ToString();

                    LoggedInUser.SetUserPassword(userRow["username"].ToString(), userRow["password"].ToString());
                    txtCurrentPassword.Text = "*******"; 
                    
                    txtCurrentBio.Text = userRow["bio"].ToString();

                    
                }
                else
                {
                    MessageBox.Show("Could not retrieve user profile. User may not exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load profile: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void guna2Button6_Click(object sender, EventArgs e) 
        {
            try
            {
                if (LoggedInUser.UserId == null || LoggedInUser.UserId <= 0)
                {
                    MessageBox.Show("No user is logged in. Please log in first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string newUsername = txtEditUsername.Text.Trim();
                string newPassword = txtEditPassword.Text; 
                string newBio = txtEditBio.Text.Trim();

                
                string updateUsername = null;
                string updatePassword = null;
                string updateBio = null;

                if (!string.IsNullOrEmpty(newUsername) && !newUsername.Equals(txtCurrentUsername.Text, StringComparison.OrdinalIgnoreCase))
                {
                    updateUsername = newUsername;
                }
                if (!string.IsNullOrEmpty(newPassword)) 
                {
                    updatePassword = newPassword;
                }
                if (!string.IsNullOrEmpty(newBio) && !newBio.Equals(txtCurrentBio.Text, StringComparison.OrdinalIgnoreCase))
                {
                    updateBio = newBio;
                }

                
                if (updateUsername == null && updatePassword == null && updateBio == null)
                {
                    MessageBox.Show("No changes detected. Please enter new data to update your profile.", "No Changes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                bool isUpdated = UserBL.UpdateUserProfile(LoggedInUser.UserId.Value, updateUsername, updatePassword, updateBio);

                if (isUpdated)
                {
                    MessageBox.Show("Profile updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    LoadCurrentUserProfile();
                    if (updateUsername != null)
                    {
                        LoggedInUser.SetUser(LoggedInUser.UserId.Value, updateUsername);
                    }
                }
                else
                {
                    MessageBox.Show("Profile update failed. No changes were applied, or an issue occurred.", "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2HtmlLabel2_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            Feed_From feed_From = new Feed_From();
            feed_From.Show();
            this.Hide();
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            Post p = new Post();
            p.Show();
            this.Hide();
        }

        private void guna2Button8_Click(object sender, EventArgs e)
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

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            main m = new main();
            m.Show();
            this.Hide();
        }

        private void guna2HtmlLabel4_Click(object sender, EventArgs e)
        {

        }
    }
}
