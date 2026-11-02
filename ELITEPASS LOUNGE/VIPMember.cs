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
    public partial class VIPMember : Form
    {
        public VIPMember()
        {
            InitializeComponent();

            cmbTier.Items.Clear();
            cmbTier.Items.Add("Silver");
            cmbTier.Items.Add("Gold");
            cmbTier.Items.Add("Platinum");

           
            cmbDiscount.Items.Clear();
            cmbDiscount.Items.Add("5%");
            cmbDiscount.Items.Add("10%");
            cmbDiscount.Items.Add("20%");

            LoadMembers();
        }

        private void VIPMember_Load(object sender, EventArgs e)
        {
            LoadMembers();
        }
        private void LoadMembers()
        {
            try
            {
                string query = @"
            SELECT
                MemberID,
                MemberName,
                ContactNumber,
                Address,
                MembershipTier,
                Discountprecent
            FROM VIPMEMBER
            ORDER BY MemberID ASC";

                SqlDataAdapter da =
                    new SqlDataAdapter(query, DBConnection.con);

                DataTable dt = new DataTable();

                da.Fill(dt);

               
                dataGridView1.AutoGenerateColumns = true;

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = dt;

                
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error loading VIP members.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        

        private void btnAdd_Click(object sender, EventArgs e)
        {
            
            if (txtMemberName.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Please enter the member name.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtMemberName.Focus();
                return;
            }

            
            if (txtContact.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Please enter the contact number.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtContact.Focus();
                return;
            }

            
            if (txtAddress.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Please enter the address.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtAddress.Focus();
                return;
            }

            if (cmbTier.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please select a tier.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                cmbTier.Focus();
                return;
            }

            
            if (cmbDiscount.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please select a discount.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                cmbDiscount.Focus();
                return;
            }

            try
            {
                string query = @"
                    INSERT INTO VIPMEMBER
                    (
                        MemberName,
                        ContactNumber,
                        Address,
                        MembershipTier,
                        DiscountPrecent
                    )
                    VALUES
                    (
                        @MemberName,
                        @ContactNumber,
                        @Address,
                        @MembershipTier,
                        @DiscountPrecent
                    )";

                SqlCommand cmd =
                    new SqlCommand(query, DBConnection.con);

                cmd.Parameters.AddWithValue(
                    "@MemberName",
                    txtMemberName.Text.Trim());

                cmd.Parameters.AddWithValue(
                    "@ContactNumber",
                    txtContact.Text.Trim());

                cmd.Parameters.AddWithValue(
                    "@Address",
                    txtAddress.Text.Trim());

                cmd.Parameters.AddWithValue(
                    "@MembershipTier",
                    cmbTier.SelectedItem.ToString());

                cmd.Parameters.AddWithValue(
                    "@DiscountPrecent",
                    cmbDiscount.SelectedItem.ToString());

                DBConnection.con.Open();

                cmd.ExecuteNonQuery();

                DBConnection.con.Close();

                MessageBox.Show(
                    "VIP member added successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // Refresh DataGridView
                LoadMembers();

                // Clear fields
                ClearFields();
            }
            catch (Exception ex)
            {
                if (DBConnection.con.State ==
                    ConnectionState.Open)
                {
                    DBConnection.con.Close();
                }

                MessageBox.Show(
                    "Error adding VIP member.\n\n" +
                    ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
           
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show(
                    "Please select a member from the DataGridView.",
                    "Select Member",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            // Get MemberID
            int memberID =
    Convert.ToInt32(
        dataGridView1.CurrentRow.Cells[0].Value);

            if (txtMemberName.Text.Trim() == "")
            {
                MessageBox.Show(
                    "Please enter the member name.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtMemberName.Focus();
                return;
            }

            if (cmbTier.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please select a tier.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (cmbDiscount.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please select a discount.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                string query = @"
                    UPDATE VIPMEMBER
                    SET
                        MemberName = @MemberName,
                        Contact = @ContactNumber,
                        Address = @Address,
                        Tier = @MembershipTier,
                        Discount = @DiscountPrecent
                    WHERE MemberID = @MemberID";

                SqlCommand cmd =
                    new SqlCommand(query, DBConnection.con);

                cmd.Parameters.AddWithValue(
                    "@MemberName",
                    txtMemberName.Text.Trim());

                cmd.Parameters.AddWithValue(
                    "@ContactNumber",
                    txtContact.Text.Trim());

                cmd.Parameters.AddWithValue(
                    "@Address",
                    txtAddress.Text.Trim());

                cmd.Parameters.AddWithValue(
                    "@MembershipTier",
                    cmbTier.SelectedItem.ToString());

                cmd.Parameters.AddWithValue(
                    "@DiscountPrecent",
                    cmbDiscount.SelectedItem.ToString());

                cmd.Parameters.AddWithValue(
                    "@MemberID",
                    memberID);

                DBConnection.con.Open();

                int rows = cmd.ExecuteNonQuery();

                DBConnection.con.Close();

                if (rows > 0)
                {
                    MessageBox.Show(
                        "VIP member updated successfully.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    // Refresh DataGridView
                    LoadMembers();

                    // Clear fields
                    ClearFields();
                }
                else
                {
                    MessageBox.Show(
                        "Member was not found.",
                        "Update",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                if (DBConnection.con.State ==
                    ConnectionState.Open)
                {
                    DBConnection.con.Close();
                }

                MessageBox.Show(
                    "Error updating VIP member.\n\n" +
                    ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show(
                    "Please select a member from the DataGridView.",
                    "Select Member",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            int memberID =
    Convert.ToInt32(
        dataGridView1.CurrentRow.Cells[0].Value);

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this VIP member?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                string query = @"
                    DELETE FROM VIPMEMBER
                    WHERE MemberID = @MemberID";

                SqlCommand cmd =
                    new SqlCommand(query, DBConnection.con);

                cmd.Parameters.AddWithValue(
                    "@MemberID",
                    memberID);

                DBConnection.con.Open();

                int rows = cmd.ExecuteNonQuery();

                DBConnection.con.Close();

                if (rows > 0)
                {
                    MessageBox.Show(
                        "VIP member deleted successfully.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    LoadMembers();

                    ClearFields();
                }
                else
                {
                    MessageBox.Show(
                        "Member was not found.",
                        "Delete",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (SqlException ex)
            {
                if (DBConnection.con.State ==
                    ConnectionState.Open)
                {
                    DBConnection.con.Close();
                }

                MessageBox.Show(
                    "This member cannot be deleted because " +
                    "they may be connected to existing orders.\n\n" +
                    ex.Message,
                    "Cannot Delete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                if (DBConnection.con.State ==
                    ConnectionState.Open)
                {
                    DBConnection.con.Close();
                }

                MessageBox.Show(
                    "Error deleting VIP member.\n\n" +
                    ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
        private void ClearFields()
        {
            txtMemberName.Clear();
            txtContact.Clear();
            txtAddress.Clear();

            cmbTier.SelectedIndex = -1;
            cmbDiscount.SelectedIndex = -1;

            txtMemberName.Focus();

            // Remove DataGridView selection
            dataGridView1.ClearSelection();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtSearch.Text.Trim() == "")
            {
                LoadMembers();
                return;
            }

            try
            {
                string query = @"
                    SELECT
                        MemberID,
                        MemberName,
                        ContactNumber,
                        Address,
                        MembershipTier,
                        DiscountPrecent
                    FROM VIPMEMBER
                    WHERE
                        MemberName LIKE @Search
                        OR ContactNumber LIKE @Search
                        OR Address LIKE @Search
                        OR MembershipTier LIKE @Search
                        OR DiscountPrecent LIKE @Search
                    ORDER BY MemberID ASC";

                SqlDataAdapter da =
                    new SqlDataAdapter(
                        query,
                        DBConnection.con);

                da.SelectCommand.Parameters.AddWithValue(
                    "@Search",
                    "%" + txtSearch.Text.Trim() + "%");

                DataTable dt = new DataTable();

                da.Fill(dt);

                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error searching VIP members.\n\n" +
                    ex.Message,
                    "Search Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            try
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                

                txtMemberName.Text =
                    row.Cells[1].Value?.ToString();

                txtContact.Text =
                    row.Cells[2].Value?.ToString();

                txtAddress.Text =
                    row.Cells[3].Value?.ToString();

                string tier =
                    row.Cells[4].Value?.ToString();

                string discount =
                    row.Cells[5].Value?.ToString();

                if (!string.IsNullOrEmpty(tier))
                {
                    cmbTier.SelectedItem = tier;
                }

                if (!string.IsNullOrEmpty(discount))
                {
                    cmbDiscount.SelectedItem = discount;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error selecting member.\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btndashBoard_Click(object sender, EventArgs e)
        {
            DashBoard dashboardForm = new DashBoard();
            dashboardForm.Show();
            this.Hide();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
    


