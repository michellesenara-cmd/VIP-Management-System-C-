using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace ELITEPASS_LOUNGE
{
    public partial class RegisterStaff : Form
    {
        public RegisterStaff()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Check whether all fields are filled
            if (string.IsNullOrWhiteSpace(txtStaffID.Text) ||
                string.IsNullOrWhiteSpace(txtUserName.Text) ||
                string.IsNullOrWhiteSpace(txtPassWord.Text) ||
                string.IsNullOrWhiteSpace(txtConfirmPassWord.Text) ||
                string.IsNullOrWhiteSpace(cmbRole.Text))
            {
                MessageBox.Show(
                    "Please fill in all fields.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }
            if (txtPassWord.Text != txtConfirmPassWord.Text)
            {
                MessageBox.Show(
                    "Passwords do not match.",
                    "Password Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtConfirmPassWord.Focus();
                return;
            }
            try
            {
                DBConnection.con.Open();

                // Check whether Staff ID already exists
                string checkStaffQuery =
                    "SELECT COUNT(*) FROM STAFF WHERE StaffID = @StaffID";

                using (SqlCommand checkStaffCommand =
                    new SqlCommand(checkStaffQuery, DBConnection.con))
                {
                    checkStaffCommand.Parameters.AddWithValue(
                        "@StaffID",
                        txtStaffID.Text.Trim());

                    int staffCount =
                        Convert.ToInt32(checkStaffCommand.ExecuteScalar());

                    if (staffCount > 0)
                    {
                        MessageBox.Show(
                            "This Staff ID already exists.",
                            "Registration Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }
                }

                // Check whether Username already exists
                string checkUsernameQuery =
                    "SELECT COUNT(*) FROM STAFF WHERE UserName = @UserName";

                using (SqlCommand checkUsernameCommand =
                    new SqlCommand(checkUsernameQuery, DBConnection.con))
                {
                    checkUsernameCommand.Parameters.AddWithValue(
                        "@UserName",
                        txtUserName.Text.Trim());

                    int usernameCount =
                        Convert.ToInt32(checkUsernameCommand.ExecuteScalar());

                    if (usernameCount > 0)
                    {
                        MessageBox.Show(
                            "This username already exists.",
                            "Registration Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }
                }
                // Insert staff member
                string insertQuery = @"
                    INSERT INTO STAFF
                    (StaffID, UserName, Password, Role)
                    VALUES
                    (@StaffID, @UserName, @Password, @Role)";

                using (SqlCommand insertCommand =
                    new SqlCommand(insertQuery, DBConnection.con))
                {
                    insertCommand.Parameters.AddWithValue(
                        "@StaffID",
                        txtStaffID.Text.Trim());

                    insertCommand.Parameters.AddWithValue(
                        "@UserName",
                        txtUserName.Text.Trim());

                    insertCommand.Parameters.AddWithValue(
                        "@Password",
                        txtPassWord.Text);

                    insertCommand.Parameters.AddWithValue(
                        "@Role",
                        cmbRole.Text);

                    int result = insertCommand.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MessageBox.Show(
                            "Staff account registered successfully!",
                            "Registration Successful",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

                        // Clear the form
                        txtStaffID.Clear();
                        txtUserName.Clear();
                        txtPassWord.Clear();
                        txtConfirmPassWord.Clear();
                        cmbRole.SelectedIndex = -1;

                        txtStaffID.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database Error:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                // Always close the database connection
                if (DBConnection.con.State == ConnectionState.Open)
                {
                    DBConnection.con.Close();
                }
            }
        }





        private void RegisterStaff_Load(object sender, EventArgs e)
        {
            // Hide password characters
            txtPassWord.PasswordChar = '*';
            txtConfirmPassWord.PasswordChar = '*';

            // Add roles to ComboBox
            cmbRole.Items.Clear();

            cmbRole.Items.Add("Administrator");
            cmbRole.Items.Add("Staff");

            cmbRole.SelectedIndex = -1;
        }

        private void LLogin_Click(object sender, EventArgs e)
        {
            Login loginForm = new Login();

            loginForm.Show();

            this.Hide();
        }
    }
}
