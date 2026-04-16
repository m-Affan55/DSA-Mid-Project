using backend;
using backend.BL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;


namespace front_End.UI
{
    public partial class CreateAcc : Form
    {
        public CreateAcc()
        {
            InitializeComponent();
        }

        private void guna2Button2_Click(object sender, EventArgs e) 
        {
            try
            {
                string username = guna2TextBox1.Text.Trim(); 
                string password = guna2TextBox2.Text.Trim(); 
                string bio = guna2TextBox3.Text.Trim();      

                
                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(bio))
                {
                    MessageBox.Show("Please fill in all fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                bool isAdded = UserBL.RegisterUser(username, password, bio);


                if (isAdded)
                {
                    MessageBox.Show("Account registered successfully! You can now log in.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    
                    Form1 login = new Form1();
                    login.Show();
                    this.Hide(); 
                }
                else
                {
                    MessageBox.Show("Registration failed. This might be a database error or the username already exists.", "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (ArgumentException ex) 
            {
                MessageBox.Show(ex.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex) 
            {
                MessageBox.Show("An unexpected error occurred during registration: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

}
