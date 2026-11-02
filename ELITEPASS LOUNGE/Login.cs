using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ELITEPASS_LOUNGE
{
    public partial class Login : Form

    {

        public Login()
        {
            InitializeComponent();
        }

        private void Login_Load(object sender, EventArgs e)
        {
            LabelError.Visible = false;
            txtPassWord.UseSystemPasswordChar = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
       
            if (string.IsNullOrWhiteSpace(txtUserName.Text) ||
                string.IsNullOrWhiteSpace(txtPassWord.Text))
            {
                LabelError.Text = "User Name or Password cannot be empty.";
                LabelError.Visible = true;

                return;
            }
            try
            {
               
                DBConnection.con.Open();

                // Check username and password
                string query = @"SELECT COUNT(*)
                                 FROM STAFF
                                 WHERE UserName = @UserName
                                 AND Password = @PassWord";

                int count;

                using (SqlCommand command =
                    new SqlCommand(query, DBConnection.con))
                {
                    command.Parameters.AddWithValue(
                        "@UserName",
                        txtUserName.Text.Trim());

                    command.Parameters.AddWithValue(
                        "@PassWord",
                        txtPassWord.Text);

                  count =
                        Convert.ToInt32(command.ExecuteScalar());

                }
              
                if (count > 0)
                {
                    LabelError.Visible = false;

                    MessageBox.Show(
                        "Login Successful!",
                        "Welcome",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                  
                    string loggedInUserName = txtUserName.Text.Trim();

                    DashBoard dashboardForm = new DashBoard(loggedInUserName);
                    dashboardForm.Show();

                  
                    this.Hide();
                }
                else
                {
                    LabelError.Text =
                        "Invalid User Name or Password.";

                    LabelError.Visible = true;

                    txtPassWord.Clear();
                    txtPassWord.Focus();
                }
            }
            
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database Error: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                // Always close database connection
                if (DBConnection.con.State == ConnectionState.Open)
                {
                    DBConnection.con.Close();
                }
            }
        }

        private void LReg_Click(object sender, EventArgs e)
        {
            RegisterStaff registerForm = new RegisterStaff();

            registerForm.Show();

            this.Hide();
        }
    }
}
