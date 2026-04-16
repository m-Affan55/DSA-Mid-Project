using front_End.UI;
using Microsoft.VisualBasic.ApplicationServices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using backend;
using backend.BL;

namespace front_End
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2PictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            UI.CreateAcc acc = new UI.CreateAcc();
            acc.Show();
            this.Hide();
        }

        private void guna2Button1_Click(object sender, EventArgs e) 
        {
            try
            {

                string username = guna2TextBox1.Text.Trim();
                string password = guna2TextBox2.Text.Trim();


                object userId = UserBL.AuthenticateUser(username, password);


                if (userId != null)
                {

                    LoggedInUser.SetUser((int)userId, username);

                    MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    Feed_From feedForm = new Feed_From();
                    feedForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    guna2TextBox2.Clear();
                    guna2TextBox1.Focus();
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred during login: " + ex.Message, "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void guna2Button2_Click_1(object sender, EventArgs e)
        {
            CreateAcc acc = new CreateAcc();
            acc.Show();
            this.Hide();
        }
    }
}
